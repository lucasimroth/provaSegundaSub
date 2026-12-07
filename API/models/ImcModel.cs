namespace API.models;

public class ImcModel{
    public int Id{get;set;}
    public string Nome{get;set;} = string.Empty;
    public double Altura{get;set;}
    public double Peso{get;set;}
    public double Imc{get;set;}
    public string Classificacao{get;set;} = string.Empty;
    public DateTime DataCriacao{get;set;} = DateTime.Now; 
}
