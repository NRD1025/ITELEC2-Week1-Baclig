enum SlotType { Regular, PWD, EV }
enum SlotStatus { Available, Reserved }

class ParkingSlot
{
    public int SlotNumber { get; }
    public SlotType Type { get; }
    public SlotStatus Status { get; private set; }
    public string VehiclePlate { get; private set; } = "";

    public ParkingSlot(int slotNumber, SlotType type)
    {
        SlotNumber = slotNumber;
        Type = type;
        Status = SlotStatus.Available;
    }

    // RULE: a reserved slot cannot be reserved again, and a plate is required.
    public bool ReserveSlot(string plate)
    {
        if (Status == SlotStatus.Reserved) return false;
        if (string.IsNullOrWhiteSpace(plate)) return false;
        VehiclePlate = plate;
        Status = SlotStatus.Reserved;
        return true;
    }

    public bool ReleaseSlot()
    {
        if (Status == SlotStatus.Available) return false;
        VehiclePlate = "";
        Status = SlotStatus.Available;
        return true;
    }
}