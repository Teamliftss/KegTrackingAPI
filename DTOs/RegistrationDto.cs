namespace KegTrackingAPI.DTOs
{
    public class RegistrationDto
    {
        public  decimal Keg_Type_Id { get; set; }
        public int Quantity {  get; set; }
        public int Registered_by { get; set; } 
    }
}
