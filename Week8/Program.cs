// See https://aka.ms/new-console-template for more information

using Week8;

Letter letter1 = new Letter("36373", 5.5);
Letter letter2 = new Letter("75755", 1.2);

Parcel parcel1 = new Parcel("6767", 6.3, "12x5x1");
Parcel parcel2 = new Parcel("4242", 2.5, "2X5X6");

CargoContainer<DeliveryItem> myCargo = new CargoContainer<DeliveryItem>();

myCargo.AddItem(letter1);
myCargo.AddItem(letter2);
myCargo.AddItem(parcel1);
myCargo.AddItem(parcel2);

Console.WriteLine(myCargo.GetTotalCost());