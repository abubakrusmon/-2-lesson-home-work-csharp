// Task 1

// class Rectangle
// {
//     public int Width;
//     public int Heigth;
//     public string Color;
//     public int GetArea()
//     {
//         return Width*Heigth;
//     }
//     public int GetPerimetr()
//     {
//         return 2*(Width+Heigth);
//     }
// }

// Task 2

// class User
// {
//     private string FirstName;
//     private string LastName ;
//     private string Username ;
//     private string Password ;
//     private bool IsLoggedIn ;

//     public void Login(string username, string password)
//     {
//         if(Username == username && Password == password)
//         {
//         System.Console.WriteLine("Пользователь успешно зарегистрирован");
//         IsLoggedIn = true;
//         }
//         else
//         {
//          System.Console.WriteLine("Ваш пароль или имя пользователя неверны");   
//         }
//     }
//     public void Logout()
//     {
//         IsLoggedIn = false;
//     }
//     public string GetFullInfo()
//     {
//     return $"{FirstName} {LastName} - {IsLoggedIn}";
//     }

// }

// Task 3

// class Author
// {
//     private string name;
//     private int age;
//     private string nationality;
//     public string Getname()
//     {
//         return name;
//     }
//     public int Getage()
//     {
//         return age;
//     }
//     public string GetNationality()
//     {
//         return nationality;
//     }
//     public void Introduce()
//     {
//         System.Console.WriteLine($"Меня зовут {name}. Мне {age} лет. Я из {nationality}.");
//     }
//     public void CelebrateBirthday()
//     {
//         age++;
//     }
//     public Author(){}
//     public Author(string name,int age)
//     {
//         this.name = name;
//         this.age = age;
//     }    
//     public Author(string name, int age,string nationality)
//     {
//         this.name = name;
//         this.age = age;
//         this.nationality = nationality;
//     }
// }

// Task 4

// class Country
// {
//     private string name;
//     private string capital;
//     private int population;
//     private string offcialLanguage;
//     public void SetCapital(string capital)
//     {
//         this.capital = capital;
//     }
//     public string GetCapital()
//     {
//         return capital;
//     }
//     public void SetPopulation(int population)
//     {
//         this.population = population;
//     }
//     public int Getpopulation()
//     {
//         return population;
//     }
//     public void SetofficialLanguage(string Language)
//     {
//         offcialLanguage = Language;
//     }
//     public string GetofficialLanguage()
//     {
//         return offcialLanguage;
//     }
    
// }
