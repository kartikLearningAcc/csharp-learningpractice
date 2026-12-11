using System.Dynamic;





var o1=new objExampleclassname("amith","nishanth",new DateOnly(1978,1,1));
var o2=new objExampleclassname("ani","patil",new DateOnly(1979,1,1));
List<objExampleclassname>people=[o1,o2];

 public class objExampleclassname(string fname,string lname, DateOnly birthday)
{
    // encapsulation in c#
    public string First{get;set;}=fname;
    public string Last{get;set;}=lname;
    public DateOnly Birthday{get;set;}= birthday;
}
// in heritence in c#
public abstract class Pet(string firstn)
{
    public string First{get;}=firstn;
    public abstract string Makenoise();
}
public class cat(string firstn) : Pet(firstn)
{
    
    public override string Makenoise(){return "meaow";}
}
public class dog(string firstn) : Pet(firstn)
{
    public override string Makenoise(){return "bow bow";}
}

















//     {
//        this.fname=fname;
//         this.lname=lname;
//         this.birthday=birthday;
//     }





//     public class objExampleclassname
// {
//  private string fname;
//     private string lname;
//     private DateOnly birthday;
//     public objExampleclassname(string fname,string lname, DateOnly birthday)
//     {
//        this.fname=fname;
//         this.lname=lname;
//         this.birthday=birthday;
//     }
//     public string getFname()
//     {
//         return fname;
//     }
//     public void setFname()
//     {
//         this.fname=fname;
//     }
// }
// public class main
// {
//     objExampleclassname o11= new objExampleclassname("amith","veereshi",new DateOnly(1940,1,1));
//         objExampleclassname o2= new objExampleclassname("prateek","sagameshwar",new DateOnly(1940,1,1));
// }