using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

public class Identidade{
   public string nome{get;set;}
    public int idade{get;set;}
    public string genero{get;set;}
    
}

class Program{

static void Main(string[]args){
    var meujason="jason.Json";
    //início
     Console.Clear();
    Console.WriteLine("digite seu nome:");
    string nomeA=Console.ReadLine();
    
    Console.WriteLine("digite sua idade:");
    int idadeA=int.Parse(Console.ReadLine());
    
    Console.WriteLine("digite seu gênero:");
    string generoA=Console.ReadLine();
    Console.Clear();
    
    Console.WriteLine("digite seu nome:");
    string nomeB=Console.ReadLine();
    
    Console.WriteLine("digite sua idade:");
    int idadeB=int.Parse(Console.ReadLine());
    
    Console.WriteLine("digite seu gênero:");
    string generoB=Console.ReadLine();
    
    //lista
    
    List<Identidade>inden= new List <Identidade>(){
        new Identidade{nome=nomeA, idade=idadeA, genero=generoA},
        new Identidade{nome=nomeB, idade=idadeB, genero=generoB}
    };
    
    //serialização:
    
    var metodo= new JsonSerializerOptions{WriteIndented=true};
    string serialize=JsonSerializer.Serialize(inden, metodo);
    
    //Deserialização:
    
    File.WriteAllText(meujason, serialize);
    string ler=File.ReadAllText(meujason);
    var ine=JsonSerializer.Deserialize<List<Identidade>>(ler,metodo);
    Console.Clear();
    //filtragem LINQ:
    
    Console.WriteLine("deseja filtrar?(caso sim, digite o nome da pessoa:");
    string nomeC=Console.ReadLine();
    Console.Clear();
    if(!string.IsNullOrEmpty(nomeC)){
     var pessoafil= ine.Where(i=>i.nome.Equals(nomeC, StringComparison.OrdinalIgnoreCase)).ToList();
     if(pessoafil.Any()){
         foreach(var t in pessoafil){
             Console.WriteLine($"nome:{t.nome}, idade:{t.idade}, genero:{t.genero}");
         }
     }else{
         Console.WriteLine("não existe ninguém com esse nome!");
     }
    }
    
    
    
}
    
}

