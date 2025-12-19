using System;

namespace AnimalLibrary
{
    public enum eClassificationAnimal
    {
        Herbivores, 
        Carnivores, 
        Omnivores   
    }

    public enum eFavoriteFood
    {
        Meat,
        Plants,
        Everything
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class CustomCommentAttribute : Attribute
    {
        public string Comment { get; }

        public CustomCommentAttribute(string comment)
        {
            Comment = comment;
        }
    }

    [CustomComment("Базовый абстрактный класс, описывающий любое животное.")]
    public abstract class Animal
    {
        public string Country { get; set; }
        public bool HideFromOtherAnimals { get; set; }
        public string Name { get; set; }
        public string WhatAnimal { get; set; }

        public Animal(string country, string name, string whatAnimal)
        {
            Country = country;
            Name = name;
            WhatAnimal = whatAnimal;
        }

    
        public void Deconstruct()
        {

            Console.WriteLine($"{Name} был деконструирован.");
        }

        public abstract eClassificationAnimal GetClassificationAnimal();
        public abstract eFavoriteFood GetFavoriteFood();
        public abstract void SayHello();
    }

    [CustomComment("Класс, описывающий корову. Дает молоко.")]
    public class Cow : Animal
    {
        public Cow(string country, string name) : base(country, name, "Cow") { }

        public override eClassificationAnimal GetClassificationAnimal() => eClassificationAnimal.Herbivores;
        public override eFavoriteFood GetFavoriteFood() => eFavoriteFood.Plants;

        public override void SayHello()
        {
            Console.WriteLine("Moooo!");
        }
    }

    [CustomComment("Класс, описывающий льва. Царь зверей.")]
    public class Lion : Animal
    {
        public Lion(string country, string name) : base(country, name, "Lion") { }

        public override eClassificationAnimal GetClassificationAnimal() => eClassificationAnimal.Carnivores;
        public override eFavoriteFood GetFavoriteFood() => eFavoriteFood.Meat;

        public override void SayHello()
        {
            Console.WriteLine("Roar!");
        }
    }

    [CustomComment("Класс, описывающий свинью. Очень умное животное.")]
    public class Pig : Animal
    {
        public Pig(string country, string name) : base(country, name, "Pig") { }

        public override eClassificationAnimal GetClassificationAnimal() => eClassificationAnimal.Omnivores;
        public override eFavoriteFood GetFavoriteFood() => eFavoriteFood.Everything;

        public override void SayHello()
        {
            Console.WriteLine("Oink-oink!");
        }
    }
}