public class Cat : Pet, ITalkable
{
    public int MousesKilled { get; private set; }

    public Cat(int mousesKilled, string name) : base(name)
    {
        MousesKilled = mousesKilled;
    }

    public void AddMouse() => MousesKilled++;

    public string Talk() => "Meow";

    public override string ToString() => $"Cat: name={name} mousesKilled={MousesKilled}";
}