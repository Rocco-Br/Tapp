namespace Tapp.Api.Auth;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Employee = "Employee";
    public const string Guest = "Guest";

    public static readonly string[] All = [Admin, Employee, Guest];
}

public static class Policies
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Guest = "Guest";
}
