using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Threading;

namespace PluginInterface
{
    public interface IPlugin
    {
        string Name { get; }
        string Author { get; }
        Task TransformAsync(Bitmap bitmap, IProgress<int> progress, CancellationToken token);
    }

    public class VersionAttribute : Attribute
    {
        public int Major { get; private set; }
        public int Minor { get; private set; }

        public VersionAttribute(int major, int minor)
        {
            Major = major;
            Minor = minor;
        }
    }
}