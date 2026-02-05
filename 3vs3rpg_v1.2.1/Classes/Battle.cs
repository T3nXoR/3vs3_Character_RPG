namespace Classes
{
    public class Battle // 전투 시뮬레이션 구현
    {
        public Player player1;
        public Player player2;
        public List<Player> players;
        public int turn = 1;

        public Battle(Player p1, Player p2) // 생성자
        {
            player1 = p1;
            player2 = p2;
            players = [player1, player2];
        }
        public void Shuffle<T>(List<T> list)
        {
            // 리스트를 셔플하는 함수(Fisher-Yates 알고리즘 사용)
            // 캐릭터 행동 순서를 랜덤으로 지정하는 데 필요.
            Random rng = new();
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public void player_action(Player current_order_player, Player opponent, Character current_order_character)
        {
        label1: int action; string input_action = Console.ReadLine()!;

            if (int.TryParse(input_action, out action) && action == 1) // 평타
            {
                Console.WriteLine("Whose opponent's character do you attack?(1~3)");
            label2: int target_num; string input_target_num = Console.ReadLine()!;
                if (int.TryParse(input_target_num, out target_num) &&
                1 <= target_num && target_num <= (int)GAME_ENUM.CHARACTERS_PER_DECK)
                {
                    current_order_character.Damage
                        (current_order_character.Dmg, opponent.player_deck[target_num - 1]);
                }
                else
                {
                    Console.WriteLine("Invalid input. Try again.");
                    goto label2; // 시전 대상 다시 입력
                }
            }
            else if (int.TryParse(input_action, out action) && action == 2) // 스킬 사용
            {
                if (current_order_character.TurnsUntilSkillReady > 0) // 스킬 쿨다운이 아직 남아있으면 
                {
                    Console.WriteLine($"{current_order_character.Name}'s skill is still not ready.");
                    Console.WriteLine($"(Remaining turns until skill ready: {current_order_character.TurnsUntilSkillReady})");
                    goto label1;
                }
                if (current_order_character is Knight) // 기사(방어력 증가)
                {
                    current_order_character.UseSkill();
                }
                else if (current_order_character is Warrior || current_order_character is Archer) // 전사(공격) 또는 궁수(저격)
                {
                    Console.WriteLine("Whose opponent's character do you attack?(1~3)");
                label2: int target_num; string input_target_num = Console.ReadLine()!;
                    if (int.TryParse(input_target_num, out target_num) &&
                    1 <= target_num && target_num <= (int)GAME_ENUM.CHARACTERS_PER_DECK)
                    {
                        current_order_character.UseSkill(opponent.player_deck[target_num - 1]);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Try again.");
                        goto label2; // 시전 대상 다시 입력
                    }
                }
                else if (current_order_character is Wizard) // 마법사(메테오 공격)
                {
                    current_order_character.UseSkill(opponent);
                }
                else if (current_order_character is Healer) // 치유사(치유)
                {
                    Console.WriteLine("Whose your character do you heal?(1~3)");
                label2: int target_num; string input_target_num = Console.ReadLine()!;
                    if (int.TryParse(input_target_num, out target_num) &&
                    1 <= target_num && target_num <= (int)GAME_ENUM.CHARACTERS_PER_DECK)
                    {
                        current_order_character.UseSkill(current_order_player.player_deck[target_num - 1]);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Try again.");
                        goto label2; // 시전 대상 다시 입력
                    }
                }
                current_order_character.TurnsUntilSkillReady = current_order_character.SkillCoolDown;
            }
            else
            {
                Console.WriteLine("Invalid input. Try again.");
                goto label1; // 행동 다시 입력
            }
        }
        public void start()
        {
            player1.ChooseCharacters();
            player2.ChooseCharacters();

            while (player1.HasDeckAlive() && player2.HasDeckAlive()) // 둘 중 한 명의 덱이 전멸하면 게임 종료.
            {
                Console.WriteLine($"Current turn: {turn}"); // 현재 턴 출력
                List<List<int>> index_list = [[0, 0], [0, 1], [0, 2], [1, 0], [1, 1], [1, 2]]; // 캐릭터 순서를 나타내는 이중 리스트

                Shuffle(index_list); // 순서들을 랜덤으로 섞음.

                foreach (List<int> pair in index_list)
                {
                    // 매 턴마다 6명의 캐릭터가 순서를 랜덤으로 부여받고,
                    // 각각 한 번씩 공격을 함.
                    Player current_order_player = players[pair[0]];
                    Character current_order_character = current_order_player.player_deck[pair[1]];

                    if (!current_order_character.IsAlive)
                    {
                        continue; // 해당 캐릭터가 죽어 있으면 패스.
                    }
                    current_order_character.IsTurn = true;
                    current_order_character.OnTurnStart(); // 본인 턴 시작 시 남아있는 스킬 대기 턴 감소.

                    player1.DisplayTeamStatus();
                    player2.DisplayTeamStatus();
                    Console.WriteLine("+-------------------------------------------------");

                    Console.WriteLine($"Current attack order: {current_order_player.player_name}'s " +
                        $"character {pair[1] + 1}({current_order_character.Name})");
                    Console.WriteLine("Click 1 to use general attack, and 2 to use skill.");

                    player_action(current_order_player, current_order_player.opponent!, current_order_character);
                    current_order_character.IsTurn = false;
                    if (!player1.HasDeckAlive() || !player2.HasDeckAlive()) { goto label_end; } // 한 쪽이 전멸하면 바로 게임 종료.
                }
                turn++;
            }
        label_end:
            if (!player1.HasDeckAlive())
            {
                Console.WriteLine($"Match Result: {player2.player_name} wins");
                Console.WriteLine("=========================================");
            }
            else if (!player2.HasDeckAlive())
            {
                Console.WriteLine($"Match Result: {player1.player_name} wins");
                Console.WriteLine("=========================================");
            }
        }
    }
}