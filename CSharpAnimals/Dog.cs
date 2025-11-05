public class Dog : Pet, ITalkable
{
    public bool Friendly { get; set; }

    public Dog(bool friendly, string name) : base(name)
    {
        Friendly = friendly;
    }

    public string Talk() => "Bark";

    public override string ToString() => $"Dog: name={name} friendly={Friendly}";
}