using ICICIBank.SavingsBanking;//import the namespaces here.
using ICICIBank.LoanAccount;

namespace mynamespace
{
    class Program
    {
        static void Main()
        {
            //create object old way of calling the namespaces
            ICICIBank.SavingsBanking.BankAccount c1 = new ICICIBank.SavingsBanking.BankAccount();
            ICICIBank.LoanAccount.PersonalLoanAccount c2 =new ICICIBank.LoanAccount.PersonalLoanAccount();
            BankAccount baObj=new BankAccount();//if you import the namespace it will not throw any error
            PersonalLoanAccount plObj=new PersonalLoanAccount();
            //call the method
            c1.Deposit();
            baObj.Deposit();
            c2.LoadAccount();
            plObj.LoadAccount();
            System.Console.ReadKey();
        }
    }
}


/*output:
ICICIBank.SavingsBanking.BankAccount.Deposit
ICICIBank.SavingsBanking.BankAccount.Deposit
my loan account number is:1354656
my loan account number is:1354656
*/