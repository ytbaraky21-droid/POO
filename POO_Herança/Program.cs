class ClassePai{
    private int atributoPai;
    public ClassePai(){Console.WriteLine("Classe Pai!"); }
    }
class ClasseFilha : ClassePai
{
    private int atributoFilha;
    public ClasseFilha() { Console.WriteLine("Classe Filha!"); }
}
 class Program { 
    static void Main(string[] args){

        ClasseFilha novoObjeto = new ClasseFilha();
    }
    
 }