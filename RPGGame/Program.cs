namespace RPGGame
{
    public class Program
    {

        static void Main(string[] args)
        {
            Player player = new Player();
            Enemy enemy = new Enemy();
            while(true){
                Console.WriteLine("1:攻撃2:ステータス確認3:終了");
                int select = int.Parse(Console.ReadLine());

                switch (select)
                {
                    case 1:
                        int damage = player.Attack();
                        enemy.OnDamage(damage);
                        if (!enemy == 0)
                        {
                            int damage2 = enemy.Attack2();
                            player.OnDamage2(damage);
                        }
                        break;
                    case 2:
                        break;
                    case 0:
                        return;


                }
            }
        }

    }
}
