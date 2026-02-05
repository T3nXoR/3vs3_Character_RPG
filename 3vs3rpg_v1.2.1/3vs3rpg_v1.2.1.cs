using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyGame;

/*
    3vs3 캐릭터 RPG 전투 게임(개발 시작일: 2025.7.18)
    두 플레이어는 각각 3명의 캐릭터를 고른다.
	고르고 나면, 자동적으로 생명력, 공격력, 방어력 매커니즘에 의해 전투가 진행된다.
	각 캐릭터마다 기본 공격, 스킬이 존재하는데,
    총 6명의 캐릭터가 매 턴마다 한 번씩 순서가 랜덤으로 뽑히며,
    그 순서대로 공격을 시행한다.
    매 캐릭터 차례마다 기본 공격 또는 스킬을 사용할 수 있으며,
    한 쪽의 캐릭터들이 전멸하면 게임이 끝난다.

    2025.8.1. 오전 3시 v1.0 완성
    2025.8.1. 오후 9:40 v1.0.1 터미널에서 null 관련 경고문이 뜨는 문제 수정 및 설명문 수정
    2025.8.2. 오전 2:53 v1.0.2 플레이어 덱 상태 표시 방식 수정(구분선 길이 늘림), 입력 관련 예외처리 완료
    2025.8.6. 오후 9:32 v1.1 신규 캐릭터 Archer(궁수), Wizard(마법사) 추가, 코드 간소화 및 일부 무한 루프 문제 수정
    2025.8.7. 오후 7:04 v1.2 스킬 쿨타임 추가 및 무한 루프 문제 수정, 캐릭터 상태 표시 방식 수정
    2025.8.8. 오후 9:20 v1.2.1 캐릭터 중복 선택 제한, 코드를 클래스 단위로 분할하여 따로 클래스 폴더로 묶음
*/

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Write a player1's name:");
        string name1 = Console.ReadLine()!;
        Console.Write("Write a player2's name:");
        string name2 = Console.ReadLine()!;

        MyGame.Player p1 = new(name1);
        MyGame.Player p2 = new(name2);
        p1.opponent = p2;
        p2.opponent = p1;
        MyGame.Battle battle = new(p1, p2);

        battle.start();
    }
}