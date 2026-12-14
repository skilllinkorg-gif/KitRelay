using System.Security.Cryptography;
using System.Text;
namespace KitRelay;
internal static class Photos
{
 public static string PathFor(string tag)=>Path.Combine(FileSystem.AppDataDirectory,"equipment-photos",Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tag.ToUpperInvariant())))+".image");
 public static async Task<bool> PickAsync(string tag)
 {
  var picked=await FilePicker.Default.PickAsync(new PickOptions{PickerTitle="Choose JPEG or PNG equipment photo",FileTypes=FilePickerFileType.Images});
  if(picked is null)return false;
  var file=PathFor(tag);Directory.CreateDirectory(Path.GetDirectoryName(file)!);
  var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
  try
  {
   await using var source=await picked.OpenReadAsync();var signature=new byte[8];int head=await source.ReadAtLeastAsync(signature,8,false);
   var png=head==8&&signature.SequenceEqual(new byte[]{137,80,78,71,13,10,26,10});var jpg=head>=3&&signature[0]==255&&signature[1]==216&&signature[2]==255;
   if(!png&&!jpg)throw new InvalidDataException("Choose a JPEG or PNG image.");
   await using(var dest=File.Create(temp))
   {
    await dest.WriteAsync(signature.AsMemory(0,head));long total=head;var block=new byte[8192];
    for(int n;(n=await source.ReadAsync(block.AsMemory()))>0;){total+=n;if(total>8*1024*1024)throw new InvalidDataException("Choose an image smaller than 8 MB.");await dest.WriteAsync(block.AsMemory(0,n));}
   }
   var options=new Android.Graphics.BitmapFactory.Options { InJustDecodeBounds=true };
   using var ignored=Android.Graphics.BitmapFactory.DecodeFile(temp,options);
   if(options.OutWidth<1||options.OutHeight<1||(long)options.OutWidth*options.OutHeight>20_000_000)throw new InvalidDataException("Use a valid image no larger than 20 megapixels.");
   File.Move(temp,file,true);return true;
  }
  finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
