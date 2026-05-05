using System;
using System.Collections.Generic;

interface IAvaliavel
{
    double CalcularNotaFinal();
}

abstract class Pessoa
{
    private string nome;
    private int idade;

    public Pessoa(string nome, int idade)
    {
        this.nome = nome;
        this.idade = idade;
    }

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public int Idade
    {
        get { return idade; }
        set { idade = value; }
    }
}

class Estudante : Pessoa
{
    private int numero;

    public Estudante(string nome, int idade, int numero) : base(nome, idade)
    {
        this.numero = numero;
    }

    public int Numero
    {
        get { return numero; }
        set { numero = value; }
    }
}

class Docente : Pessoa
{
    private string categoria;

    public Docente(string nome, int idade, string categoria) : base(nome, idade)
    {
        this.categoria = categoria;
    }

    public string Categoria
    {
        get { return categoria; }
        set { categoria = value; }
    }
}

class Titular : Docente
{
    public Titular(string nome, int idade) : base(nome, idade, "Titular") { }
}

class Assistente : Docente
{
    public Assistente(string nome, int idade) : base(nome, idade, "Assistente") { }
}

abstract class Avaliacao
{
    private string descricao;
    private double nota;

    public Avaliacao(string descricao, double nota)
    {
        this.descricao = descricao;
        this.nota = nota;
    }

    public string Descricao
    {
        get { return descricao; }
        set { descricao = value; }
    }

    public double Nota
    {
        get { return nota; }
        set { nota = value; }
    }

    public abstract double CalcularPonderacao();
}

class Teste : Avaliacao
{
    public Teste(double nota) : base("Teste", nota) { }

    public override double CalcularPonderacao()
    {
        return Nota * 0.30;
    }
}

class Projecto : Avaliacao
{
    public Projecto(double nota) : base("Projecto", nota) { }

    public override double CalcularPonderacao()
    {
        return Nota * 0.30;
    }
}

class ExameFinal : Avaliacao
{
    public ExameFinal(double nota) : base("Exame Final", nota) { }

    public override double CalcularPonderacao()
    {
        return Nota * 0.40;
    }
}

class UnidadeCurricular : IAvaliavel
{
    private string nome;
    private List<Estudante> estudantes;
    private List<Avaliacao> avaliacoes;

    public UnidadeCurricular(string nome)
    {
        this.nome = nome;
        this.estudantes = new List<Estudante>();
        this.avaliacoes = new List<Avaliacao>();
    }

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public void AdicionarEstudante(Estudante e)
    {
        estudantes.Add(e);
    }

    public void AdicionarAvaliacao(Avaliacao a)
    {
        avaliacoes.Add(a);
    }

    public double CalcularNotaFinal()
    {
        double total = 0;
        foreach (Avaliacao a in avaliacoes)
            total += a.CalcularPonderacao();
        return total;
    }

    public void EmitirPauta()
    {
        Console.WriteLine("Pauta da Unidade Curricular: " + nome);
        Console.WriteLine("Nota Final: " + CalcularNotaFinal());
        Console.WriteLine();
        Console.WriteLine("Estudantes inscritos:");
        foreach (Estudante e in estudantes)
            Console.WriteLine("- " + e.Nome + " (Nr: " + e.Numero + ")");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Estudante e1 = new Estudante("Luvambo da Costa", 20, 1001);
        Estudante e2 = new Estudante("Pedro Viegas", 22, 1002);
        Estudante e3 = new Estudante("Antonio Finda", 21, 1003);

        Titular t1 = new Titular("Prof. Joaquim Ventura", 35);
        Assistente a1 = new Assistente("Dr. Rosa Garcia", 24);

        UnidadeCurricular uc = new UnidadeCurricular("Programacao Orientada a Objectos");
        uc.AdicionarEstudante(e1);
        uc.AdicionarEstudante(e2);
        uc.AdicionarEstudante(e3);

        uc.AdicionarAvaliacao(new Teste(14));
        uc.AdicionarAvaliacao(new Projecto(16));
        uc.AdicionarAvaliacao(new ExameFinal(15));

        uc.EmitirPauta();

        Console.WriteLine("Docentes:");
        Console.WriteLine("- " + t1.Nome + " (" + t1.Categoria + ")");
        Console.WriteLine("- " + a1.Nome + " (" + a1.Categoria + ")");

        Console.ReadKey();
    }
}