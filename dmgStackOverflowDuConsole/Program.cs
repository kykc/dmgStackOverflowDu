using DiscUtils;

DiscUtils.Complete.SetupHelper.SetupComplete();

using var disk = DiscUtils.VirtualDisk.OpenDisk(@"D:\Home\Kykc\Downloads\reaper749_universal.dmg", FileAccess.Read);

var volumeManager = new VolumeManager(disk);

foreach (var (volume, idx) in volumeManager.GetPhysicalVolumes().Select((volume, idx) => (volume, idx)))
{
    var partition = volume.Partition;

    var fsList = FileSystemManager.DetectFileSystems(volume);

    foreach (var fsInfo in fsList)
    {
        var fs = fsInfo.Open(partition.Open());

        foreach (var dir in fs.GetDirectories(""))
        {
            Console.WriteLine("d   \\" + dir);
        }

        foreach (var f in fs.GetFiles(""))
        {
            Console.WriteLine("    \\" + f);
        }
    }
}

