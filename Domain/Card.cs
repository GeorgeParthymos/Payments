using System;

namespace Domain;

public class Card
{
    //We have to keep these properties as public because Entity Framework is not a part of this class.
    public string Id {get; set;} = Guid.NewGuid().ToString();
    public int ParticipantId {get; set;}
    public int CustomerId {get; set;}
    public int AccountId {get; set;}
    public string? PanToken {get; set;}
    public long CardNumber {get; set;}
    public int Status {get; set;}
    public DateTime CreationDate {get; set;}
    public DateTime ExpiryDate {get; set;}

}
