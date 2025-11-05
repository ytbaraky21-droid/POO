class ClassePai{ 
    private int atributoPai;
    public ClassePai(int a){
        atributoPai = a;
    Console.WriteLine("Pai :{0}",a);

    }
}
class ClasseFilha : ClassePai{
    private int atributoFilha;
    public ClasseFilha(int x) : base(x) {

        { Console.WriteLine("Classe Filha!"); }

    }
}
class Program{
    static void Main(string[] args){
        ClasseFilha novoObjeto = new ClasseFilha(100);
        Console.ReadKey();
    }
}