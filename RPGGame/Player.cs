using System;
using System.Collections.Generic;
using System.Text;

namespace RPGGame
{
    public class Player
    {
        private string name;
        private int HP;
        private int kougeki;

        public int Attack()
        {
            Random rnd = new Random();
            return rnd.Next(1, kougeki);
        }
        public int Attack2()
        {
            Random rnd = new Random();
            return rnd.Next(1, kougeki);
        }
        public void OnDamage2(int damage2)
        {
            HP -= damage2;
        }

        //private int Attack attack = new Attack();

        //string name = "勇者";
        //int HP = 100;
        //int kougeki = 20;

    }
}
