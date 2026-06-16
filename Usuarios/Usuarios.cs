public class Usuarios
{
    int Id { get; set; }
     string Name { get; set; }
    string Email { get; set; }

    public class Address
    {
       string Street { get; set; }
        string Suite { get; set; }
        string City { get; set; }   
        string Zipcode { get; set; }
         
         public class Geo
        {
            string Lat { get; set; }
            string Lng { get; set; }
        }
    }
    string Phone { get; set; }
    string Website { get; set; }       
    public class Company
    {
        string Name { get; set; }
        string CatchPhrase { get; set; }
        string Bs { get; set; }
    }       
}