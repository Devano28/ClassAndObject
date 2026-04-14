using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassAndObject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa mhs1 = new Mahasiswa();
            Mahasiswa mhs2 = new Mahasiswa();

                //Mengisi Nilai Untuk Objek Mahasiswa
                mhs1.Nim = "25.11.6431";
                mhs1.Nama = "Devano";
                mhs1.Ipk = 4.00f;

                //Memanggil Method Mengajar dan Menulis
                mhs1.Registrasi();
                mhs1.IsiKrs();

                mhs2.Nim = "25.11.6431";
                mhs2.Nama = "Depon";
                mhs2.Ipk = 4.00f;

                mhs2.Registrasi();
                mhs2.IsiKrs();

                Console.ReadKey();
            }
        }
    }
