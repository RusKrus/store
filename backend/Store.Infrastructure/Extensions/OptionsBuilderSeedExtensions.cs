using Microsoft.EntityFrameworkCore;
using Store.Domain.Enums;
using Store.Domain.Models;

namespace Store.Infrastructure.Extensions;

public static class OptionsBuilderSeedExtensions
{
  public static DbContextOptionsBuilder SeedDb(this DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseAsyncSeeding(async (context, _, ct) =>
    {
      if (!await context.Set<Product>().AnyAsync(ct))
      {
          await context.Set<Product>().AddRangeAsync(
              new Product(
                  "Gaming Mouse",
                  "Ergonomic wireless gaming mouse with adjustable DPI.",
                  """
                  This wireless mouse is shaped to support the hand during long sessions at a desk.
                  Adjustable DPI lets you switch between slower pointer movement for precise aiming
                  and faster movement across the screen without changing your usual grip.
                  """,
                  [CreateSpecGroup("Controls", ("Connection", "Wireless"), ("Sensitivity", "Adjustable DPI"))],
                  59.99m,
                  25,
                  ProductCategory.Peripherals
              ),

              new Product(
                  "Mechanical Keyboard",
                  "Compact mechanical keyboard with RGB backlight.",
                  """
                  The compact layout leaves extra room for a mouse on a small desk while keeping the
                  main typing keys within easy reach. Mechanical switches provide a distinct response
                  as you type, and RGB backlighting makes the keys easier to see in a dim room.
                  """,
                  [CreateSpecGroup("Keyboard", ("Layout", "Compact"), ("Switch type", "Mechanical"), ("Backlight", "RGB"))],
                  89.50m,
                  18,
                  ProductCategory.Peripherals
              ),

              new Product(
                  "27 Inch Monitor",
                  "27-inch IPS monitor with 1440p resolution.",
                  """
                  This 27-inch display gives you room to keep documents or browser windows side by side.
                  Its 1440p resolution keeps text and interface details sharp, while the IPS panel helps
                  the picture remain consistent when you view it from the side or share your screen.
                  """,
                  [CreateSpecGroup("Display", ("Screen size", "27 inches"), ("Panel", "IPS"), ("Resolution", "2560 × 1440"))],
                  249.00m,
                  12,
                  ProductCategory.Monitors
              ),

              new Product(
                  "USB C Hub",
                  "Seven-port USB-C hub with HDMI and power delivery.",
                  """
                  This seven-port hub brings several desktop connections together through one USB-C port.
                  Use HDMI to connect an external display and power delivery to charge a compatible
                  laptop through the hub. Display and charging support depend on the laptop's USB-C port.
                  """,
                  [CreateSpecGroup("Connectivity", ("Host connector", "USB-C"), ("Ports", "7"), ("Features", "HDMI and USB-C power delivery"))],
                  44.99m,
                  40,
                  ProductCategory.ComputerComponents
              ),

              new Product(
                  "Laptop Stand",
                  "Aluminum adjustable stand for laptops up to 17 inches.",
                  """
                  This adjustable aluminum stand raises a laptop screen to a more comfortable viewing
                  position at a desk. It supports laptops up to 17 inches and can be paired with an
                  external keyboard and mouse so the screen and typing surface can sit at different heights.
                  """,
                  [CreateSpecGroup("Stand", ("Material", "Aluminum"), ("Maximum laptop size", "17 inches"), ("Position", "Adjustable"))],
                  34.75m,
                  30,
                  ProductCategory.Accessories
              ),

              new Product(
                  "Noise Cancelling Headphones",
                  "Over-ear Bluetooth headphones with active noise cancellation.",
                  """
                  These over-ear headphones connect over Bluetooth and use active noise cancellation to
                  reduce steady background sounds such as a fan or the hum of public transport. The cups
                  fit around the ears for listening to music, podcasts, or other audio without a cable.
                  """,
                  [CreateSpecGroup("Audio", ("Fit", "Over-ear"), ("Connection", "Bluetooth"), ("Noise cancellation", "Active"))],
                  129.99m,
                  14,
                  ProductCategory.AudioEquipment
              ),

              new Product(
                  "Webcam Full HD",
                  "1080p webcam with stereo microphone and privacy shutter.",
                  """
                  This webcam captures Full HD video for meetings, lessons, or calls from a computer.
                  Its built-in stereo microphone can pick up your voice without a separate microphone.
                  Slide the privacy shutter over the lens when you finish a call or want to cover the camera.
                  """,
                  [CreateSpecGroup("Camera", ("Resolution", "1920 × 1080"), ("Microphone", "Stereo"), ("Privacy", "Lens shutter"))],
                  69.90m,
                  22,
                  ProductCategory.Peripherals
              ),

              new Product(
                  "Portable SSD 1TB",
                  "High-speed external SSD with USB 3.2 support.",
                  """
                  This portable solid-state drive provides 1 TB of external storage for project files,
                  backups, or a media library. It connects over USB 3.2 and can be moved between compatible
                  computers. Transfer speeds depend on the host port and the type of files being copied.
                  """,
                  [CreateSpecGroup("Storage", ("Capacity", "1 TB"), ("Drive type", "External SSD"), ("Interface", "USB 3.2"))],
                  119.00m,
                  16,
                  ProductCategory.StorageDevices
              ),

              new Product(
                  "Smartphone Charger",
                  "Fast 45W wall charger with dual USB-C ports.",
                  """
                  This wall charger has two USB-C ports for connecting a phone and a second compatible
                  device from the same outlet. It is rated at 45 W. The power each device receives depends
                  on what is plugged in and the charging modes supported by the devices and cables.
                  """,
                  [CreateSpecGroup("Charging", ("Rated power", "45 W"), ("Outputs", "2 × USB-C"))],
                  27.49m,
                  50,
                  ProductCategory.Accessories
              ),

              new Product(
                  "Office Chair",
                  "Mesh ergonomic office chair with lumbar support.",
                  """
                  This office chair has a mesh backrest that allows air to circulate while you sit at
                  a desk. Lumbar support helps maintain contact with the lower back during computer work,
                  reading, or meetings. The mesh design is suited to shared offices or home workspaces.
                  """,
                  [CreateSpecGroup("Chair", ("Backrest", "Mesh"), ("Lower back support", "Lumbar support"))],
                  199.95m,
                  9,
                  ProductCategory.OfficeEquipment
              )
          );
      }

      if (!await context.Set<User>().AnyAsync(u => u.Role == UserRole.SuperAdmin, ct))
      {
        await context.Set<User>().AddAsync(
          new User(
            "Root",
            "Admin",
            "belonoir@gmail.com",
            "password",
            UserRole.SuperAdmin
          ) ,ct);
      }

      await context.SaveChangesAsync(ct);
    });
    return optionsBuilder;
  }

  private static ProductSpecGroup CreateSpecGroup(
    string blockName,
    params (string Name, string Description)[] specs)
  {
    return new ProductSpecGroup
    {
      BlockName = blockName,
      Specs = specs.Select(spec => new ProductSpecItem
      {
        SpecName = spec.Name,
        SpecDescription = spec.Description
      }).ToList()
    };
  }
}
