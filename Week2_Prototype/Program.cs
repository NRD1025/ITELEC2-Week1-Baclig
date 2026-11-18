var slot1 = new ParkingSlot(1, SlotType.Regular);
var slot2 = new ParkingSlot(2, SlotType.EV);

Console.WriteLine($"1. Reserve slot 1 with ABC 123: {slot1.ReserveSlot("ABC 123")}");
Console.WriteLine($"2. Reserve slot 1 again with XYZ 789 (rule violation): {slot1.ReserveSlot("XYZ 789")}");
Console.WriteLine($"3. Slot 1 plate is still: {slot1.VehiclePlate}");
Console.WriteLine($"4. Reserve slot 2 with DEF 456: {slot2.ReserveSlot("DEF 456")}");
Console.WriteLine($"5. Release slot 1: {slot1.ReleaseSlot()}");
Console.WriteLine($"6. Reserve slot 1 again with XYZ 789: {slot1.ReserveSlot("XYZ 789")}");