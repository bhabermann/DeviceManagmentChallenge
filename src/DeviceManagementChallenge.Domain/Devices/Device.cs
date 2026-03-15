using DeviceManagementChallenge.Domain.Devices.Exceptions;

namespace DeviceManagementChallenge.Domain.Devices;

public sealed class Device
{
    private Device(Guid id, string name, string brand, DeviceState state, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Brand = brand;
        State = state;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public string Brand { get; private set; }

    public DeviceState State { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public static Device Create(Guid id, string name, string brand, DeviceState state, DateTimeOffset createdAt)
    {
        ValidateIdentity(id);
        ValidateText(name, nameof(name));
        ValidateText(brand, nameof(brand));
        ValidateState(state);

        return new Device(id, name.Trim(), brand.Trim(), state, createdAt);
    }

    public void UpdateDetails(string name, string brand, DeviceState state)
    {
        ValidateText(name, nameof(name));
        ValidateText(brand, nameof(brand));
        ValidateState(state);

        var normalizedName = name.Trim();
        var normalizedBrand = brand.Trim();
        var isMutatingNameOrBrand = !string.Equals(Name, normalizedName, StringComparison.Ordinal)
            || !string.Equals(Brand, normalizedBrand, StringComparison.Ordinal);

        if (State == DeviceState.InUse && isMutatingNameOrBrand)
        {
            throw new DeviceInUseMutationNotAllowedException();
        }

        Name = normalizedName;
        Brand = normalizedBrand;
        State = state;
    }

    public void EnsureCanBeDeleted()
    {
        if (State == DeviceState.InUse)
        {
            throw new DeviceDeletionNotAllowedException();
        }
    }

    private static void ValidateIdentity(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new DeviceValidationException("Device id cannot be empty.");
        }
    }

    private static void ValidateText(string value, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DeviceValidationException($"{propertyName} cannot be empty.");
        }
    }

    private static void ValidateState(DeviceState state)
    {
        if (!Enum.IsDefined(state))
        {
            throw new DeviceValidationException("Device state is invalid.");
        }
    }
}
