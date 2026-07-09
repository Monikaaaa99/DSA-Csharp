using System.Security.Cryptography;

class Program{

    public static string? getStart(Dictionary<string, string> tickets){
        Dictionary<string,string> reverseMap = new Dictionary<string,string>();
        foreach(var t in tickets){ // value is key and key is value ie reverse map
            reverseMap.Add(t.Value, t.Key); //value is stored in key place and key is stored in value place
        }
        foreach(var t in tickets){   // we are looping through the main map keys
            if(!reverseMap.ContainsKey(t.Key)){ //checking if that key is present in the reverse map key(which is the value of key of main map)
                return t.Key;
            }
        }
        return null;
    }
    public static void Main(string[] args){
       Dictionary<string,string> tickets = new Dictionary<string,string>();
       tickets.Add(key:"Chennai",value:"Bengaluru");
       tickets.Add(key:"Mumbai",value:"Delhi");
       tickets.Add(key:"Goa",value:"Chennai");
       tickets.Add(key:"Delhi",value:"Goa");

       string? start=getStart(tickets); 
       while(tickets.ContainsKey(start)){ // the loop runs till the start key is present in key column of the map
        Console.Write(start+"->");        // we are printing the start
        start=tickets[start];             //we are setting the start as the value of that start
       }
       Console.Write(start);             //last city which will be not present in key place ie from will be printed after exiting from loop
    }
}