using System;

namespace ConsoleApp1
{
    public class Character
    {
        private int _health;
        private int _maxHealth;

        public int MaxHealth
        {
            get { return _maxHealth; }
            set
            {
                _maxHealth = value > 0 ? value : 1;
                if (_health > _maxHealth) _health = _maxHealth;
            }
        }

        public int Health
        {
            get { return _health; }
            set
            {
                if (value < 0)
                {
                    _health = 0;
                    Console.WriteLine("Health khong the am, da gan ve 0.");
                }
                else if (value > MaxHealth)
                {
                    _health = MaxHealth;
                    Console.WriteLine("Health vuot qua MaxHealth (" + MaxHealth + "), da gan ve MaxHealth.");
                }
                else
                {
                    _health = value;
                }
            }
        }

        public Character(int maxHealth)
        {
            MaxHealth = maxHealth;
            _health = MaxHealth;
        }
    }
}
