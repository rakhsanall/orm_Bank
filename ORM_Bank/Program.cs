using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using ORM_Bank.Contexts;
using ORM_Bank.Models;

namespace ORM_Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {

        AppDbContext context=new AppDbContext();
        start:
            Console.WriteLine("Raksana Bank! \n" +
                "1.Credit Type Create \n" +
                "2.Credit Type Get By Id \n" +
                "3.Credit Type Delete\n" +
                "4.Credit Type GetAll \n" +
                "5.Credit Type Update\n" +
                "6.Credit Create\n" +
                "7.Credit Update\n" +
                "8.Credit Delete\n" +
                "9.Credit GetById\n" +
                "10.Credit GetAll\n" +
                "Choose Your Option : ");

            string answer=Console.ReadLine();
            CreditType kredit=new CreditType();

            switch (answer)
            {
                case "1":
                    Console.WriteLine("Ad yaz");
                    string name = Console.ReadLine();
                    Console.WriteLine("Description yaz");
                    string description = Console.ReadLine();
                    var type = new CreditType()
                    {
                        Name = name,
                        Description = description
                    };
                    context.Add(type);
                    var saveCount = context.SaveChanges();
                    if (saveCount == 0) Console.WriteLine( "Adding failed");
                    Console.WriteLine("Added successfully"); 
                    break;
                case "2":
                    Console.WriteLine("Id yaz");
                    string inputId = Console.ReadLine();
                    int id = int.Parse(inputId);
                    var foundType = context.CreditTypes.FirstOrDefault((x => x.Id == id));
                    if (foundType == null) Console.WriteLine("Tapilmadi");
                    Console.WriteLine(foundType.Name + foundType.Description);
                    
                    break;
                case "3":
                inpuut:
                    Console.WriteLine("Id yaz");         
                    inputId = Console.ReadLine();
                    id=int.Parse(inputId);
                    foundType = context.CreditTypes.FirstOrDefault((x => x.Id == id));
                    if (foundType == null) 
                    {
                        Console.WriteLine("Tapilmadi");
                        goto inpuut;
                    }
                         
                    context.CreditTypes.Remove(foundType);
                    context.SaveChanges();
                    Console.WriteLine("Silindi");
                    break;
                case "4":
                    Console.WriteLine("Page:");
                    string inputPage= Console.ReadLine();
                    int page=int.Parse(inputPage);
                    Console.WriteLine("Size:");
                    string inputSize=Console.ReadLine();
                    int size = int.Parse(inputSize);
                    var creditTypesList=context.CreditTypes.ToList().Skip(page*size).Take(size).AsQueryable().ToList();
                    creditTypesList.ForEach(x => Console.WriteLine(x));
                    break;
                case "5":
                input:
                    Console.WriteLine("Update ucun Id yaz");
                    inputId = Console.ReadLine();
                    id = int.Parse(inputId);
                    foundType = context.CreditTypes.FirstOrDefault((x => x.Id == id));
                    if (foundType == null)
                    {
                        Console.WriteLine("Tapilmadi");
                        goto input;
                    }
                    Console.WriteLine("Teze Ad yaz");
                    name = Console.ReadLine();
                    Console.WriteLine("Teze Description yaz");
                    description = Console.ReadLine();

                    foundType.Name = name;
                    foundType.Description = description;
                    context.Update(foundType);
                    context.SaveChanges();
                    Console.WriteLine("updated");
                    break;
                case "6":
                    Console.WriteLine("Kredit Meblegi daxil edin");
                    string CreditAmount= Console.ReadLine();
                    double amount = double.Parse(CreditAmount);
                    Console.WriteLine("Kredit Muddeti daxil edin (ay ile)");
                    string CreditDuration = Console.ReadLine();
                    double duration=double.Parse(CreditDuration);
                    Console.WriteLine("Kredit Faizi daxil edin ");
                    string CreditPercentage = Console.ReadLine();
                    double percentage = double.Parse(CreditPercentage);
                inputedId:
                    Console.WriteLine("Kredit type ID yazin");
                    context.CreditTypes.ToList().ForEach(x => Console.WriteLine(x));
                    inputId= Console.ReadLine();
                    id = int.Parse(inputId);
                    foundType = context.CreditTypes.FirstOrDefault((x => x.Id == id));
                    if (foundType == null) {
                        Console.WriteLine("Tapilmadi");
                        goto inputedId;
                    }
                    var credit = new Credit()
                    {
                        Amount=amount,
                        Duration=duration,  
                        Percentage=percentage,  
                        CreditType=foundType,
                        CreditTypeId=id
                    };
                    context.Add(credit);
                    context.SaveChanges();
                    Console.WriteLine("Credit Created");






                    break;
                case "7":

                creditId:
                    Console.WriteLine("Id yaz");
                    inputId = Console.ReadLine();
                    id = int.Parse(inputId);
                    var foundCredit = context.Credits.Include(x => x.CreditType).FirstOrDefault((x => x.Id == id));
                    if (foundCredit == null)
                    {
                        Console.WriteLine("Tapilmadi");
                        goto creditId;

                    }

                    Console.WriteLine("Kredit Meblegi daxil edin");
                    CreditAmount = Console.ReadLine();
                     amount = double.Parse(CreditAmount);
                    Console.WriteLine("Kredit Muddeti daxil edin (ay ile)");
                     CreditDuration = Console.ReadLine();
                     duration = double.Parse(CreditDuration);
                    Console.WriteLine("Kredit Faizi daxil edin ");
                     CreditPercentage = Console.ReadLine();
                     percentage = double.Parse(CreditDuration);
                inputingId:
                    Console.WriteLine("Kredit type ID yazin");
                    context.CreditTypes.ToList().ForEach(x => Console.WriteLine(x));
                    inputId = Console.ReadLine();
                    id = int.Parse(inputId);
                    foundType = context.CreditTypes.FirstOrDefault((x => x.Id == id));
                    if (foundType == null)
                    {
                        Console.WriteLine("Tapilmadi");
                        goto inputingId;
                    }
                    foundCredit.Percentage = percentage;
                    foundCredit.Amount = amount;
                    foundCredit.Duration = duration;
                    foundCredit.CreditType = foundType;
                    foundCredit.CreditTypeId = id;

                    context.Credits.Update(foundCredit);
                    context.SaveChanges();
                    Console.WriteLine("credit updated");


                    break;
                case "8":
                creditesId:
                    Console.WriteLine("Id yaz");
                    inputId = Console.ReadLine();
                    id = int.Parse(inputId);
                    foundCredit = context.Credits.Include(x => x.CreditType).FirstOrDefault((x => x.Id == id));
                    if (foundCredit == null)
                    {
                        Console.WriteLine("Tapilmadi");
                        goto creditesId;

                    }

                   context.Credits.Remove(foundCredit);
                    context.SaveChanges();
                    Console.WriteLine("silindi");
                    break;
                case "9":
                creditedId:
                    Console.WriteLine("Id yaz");
                     inputId = Console.ReadLine();
                     id = int.Parse(inputId);
                      foundCredit = context.Credits.Include(x=>x.CreditType).FirstOrDefault((x => x.Id == id));
                    if (foundCredit == null)
                    {
                    Console.WriteLine("Tapilmadi");
                        goto creditedId;

                    }
                    
                    Console.WriteLine(foundCredit);
                    break;
                case "10":
                    context.Credits.Include(x => x.CreditType).ToList().ForEach(x => Console.WriteLine(x));
                    break;

            }
            goto start;

         


        }

  

    }
}
