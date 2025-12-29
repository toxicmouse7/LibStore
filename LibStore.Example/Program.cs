using LibStore;
using LibStore.Example;

var store = Store.For<StorableThing>()
    .WithBackups(1)
    .WithVersioning("1.0.0")
    .WithDefaultValue(new StorableThing
    {
        Id = Guid.Empty,
        Name = "No name"
    })
    .Create();

var x = store.Get();

store.Update(new StorableThing
{
    Id = Guid.NewGuid(),
    Name = "Updated Name"
});

Console.Read();