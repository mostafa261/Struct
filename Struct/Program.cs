namespace Struct
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Digitlize digitlize = new Digitlize(60000);
            Digitlize digitlize2 = new Digitlize();
            digitlize2 =digitlize.AddBit(8);
     //       digitlize2=digitlize.AddGB(8);
            //Console.WriteLine(digitlize.Bit );
            //Console.WriteLine(digitlize.Byte);
            //Console.WriteLine(digitlize.KB  );
            //Console.WriteLine(digitlize.MB  );
            //Console.WriteLine(digitlize.GB  );
            //Console.WriteLine(digitlize.TB  );
            //Console.WriteLine("========================================");
            //Console.WriteLine(digitlize2.bit);
            //Console.WriteLine(digitlize2.GB );
            //Console.WriteLine(digitlize2.TB );
            DateTime dateTime =new DateTime(2001, 06,20);
            dateTime=  dateTime.AddDays(5);
            Console.WriteLine(dateTime);

   


       
        }
    }
    struct Digitlize
    {
        public long bit;

        public string Bit =>$"{(bit / bitsInbit):N0}Bit";
        public string Byte=>$"{(bit / bitsInByte):N0}Byte";
        public string KB => $"{(bit / bitsInKB):N0}KB";
        public string MB => $"{(bit / bitsInMB):N0}MG";
        public string GB => $"{(bit / bitsInGB):N0}GB";
        public string TB => $"{(bit / bitsInTB):N0}TB";

        private const long bitsInbit=1;
        private const long bitsInByte= 8;
        private const long bitsInKB = bitsInByte * 1024;
        private const long bitsInMB=  bitsInKB   * 1024;
        private const long bitsInGB=  bitsInMB * 1024;
        private const long bitsInTB=  bitsInGB * 1024;

        public Digitlize(long intialvalue)
        {
            this.bit = intialvalue;
        }

        public Digitlize AddBit(long bit) 
        {
            return Add(bit , bitsInbit);
        }
        public Digitlize AddByte(long bit)
        {
            return Add(bit , bitsInByte);
        }
        public Digitlize AddKB(long bit)
        {
            return Add(bit, bitsInKB);
        }
        public Digitlize AddMB(long bit)
        {
            return Add(bit, bitsInMB);
        }
        public Digitlize AddGB(long bit)
        {
            return Add(bit, bitsInGB);
        }
        public Digitlize AddTB(long bit)
        {
            return Add(bit, bitsInTB);
        }
        private Digitlize Add(long value, long scale) 
        {
            return new Digitlize(value*scale);
        }
    }
}
