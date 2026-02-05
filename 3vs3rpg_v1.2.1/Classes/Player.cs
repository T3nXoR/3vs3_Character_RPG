namespace Classes
{
    public class Player
    {
        public string player_name { get; } // 플레이어 이름
        public List<Character> player_deck { get; } // 플레이어 전투 덱
        public Player? opponent { get; set; } = null; // 상대방
        public Player(string name) // 생성자
        {
            player_name = name;
            player_deck = [];
        }
        public bool HasDeckAlive() // 플레이어 덱 생존 여부(전멸하면 false 리턴)
        {
            int remain_characters = (int)GAME_ENUM.CHARACTERS_PER_DECK;
            for (int i = 0; i < (int)GAME_ENUM.CHARACTERS_PER_DECK; i++)
            {
                if (!player_deck[i].IsAlive)
                {
                    remain_characters--;
                }
            }
            if (remain_characters > 0) { return true; }
            else { return false; }
        }
        public void DisplayTeamStatus() // 플레이어 덱 상태 표시
        {
            Console.WriteLine("+-------------------------------------------------");
            Console.WriteLine($"|{player_name}'s deck");
            foreach (Character character in player_deck)
            {
                character.DisplayStatus();
            }
        }
        public void ChooseCharacters() // 플레이어 캐릭터 선택
        {
            // 람다식을 사용하여 리스트에 캐릭터별로 생성 함수를 저장.
            var character_factories = new List<Func<string, Character>>
            {
                name => new Knight(),
                name => new Warrior(),
                name => new Archer(),
                name => new Wizard(),
                name => new Healer()
            };
            List<string> character_names = ["Knight", "Warrior", "Archer", "Wizard", "Healer"];
            List<int> selected_indices = [0, 1, 2, 3, 4];
            // 캐릭터 덱 구성 메시지
            Console.WriteLine($"{player_name}, Organize the deck!");
            Console.WriteLine("Choose 3 characters for inputting numbers.\n");
            for (int i = 0; i < (int)GAME_ENUM.CHARACTERS; i++)
            { Console.WriteLine($"{i}: {character_names[i]}"); }
            Console.WriteLine("\n");


            // 캐릭터 번호 입력
            for (int i = 0; i < (int)GAME_ENUM.CHARACTERS_PER_DECK; i++)
            {
                Console.Write($"character {i + 1}: ");
                string input = Console.ReadLine()!;
                int choice;

                if (int.TryParse(input, out choice) && 0 <= choice && choice < (int)GAME_ENUM.CHARACTERS)
                {
                    if (selected_indices.Contains(choice))
                    {
                        Character selected = character_factories[choice](character_names[choice]);
                        player_deck.Add(selected);
                        selected_indices.Remove(choice);
                    }
                    else // 캐릭터는 중복하여 선택 불가.
                    {
                        Console.WriteLine($"{character_names[choice]} was already selected. Try again.");
                        i--;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Try again.");
                    i--;
                }
            }
        }
    }
}