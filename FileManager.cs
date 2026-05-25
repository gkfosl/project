using System;
using System.Collections.Generic;
using System.IO;

public class FileManager
{
    private string productFile = "products.bin";
    private string supplierFile = "suppliers.bin";

    public void SaveProducts(List<Product> products)
    {
        using (BinaryWriter writer = new BinaryWriter(File.Open(productFile, FileMode.Create)))
        {
            writer.Write(products.Count);
            foreach (Product p in products)
            {
                writer.Write(p.Id);
                writer.Write(p.Name);
                writer.Write(p.Unit);
                writer.Write(p.Price);
                writer.Write(p.Quantity);
                writer.Write(p.SupplierId);
            }
        }
    }

    public List<Product> LoadProducts()
    {
        List<Product> list = new List<Product>();
        if (!File.Exists(productFile)) return list;

        using (BinaryReader reader = new BinaryReader(File.Open(productFile, FileMode.Open)))
        {
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                Product p = new Product();
                p.Id = reader.ReadInt32();
                p.Name = reader.ReadString();
                p.Unit = reader.ReadString();
                p.Price = reader.ReadDouble();
                p.Quantity = reader.ReadInt32();
                p.SupplierId = reader.ReadInt32();
                list.Add(p);
            }
        }
        return list;
    }

    public void SaveSuppliers(List<Supplier> suppliers)
    {
        using (BinaryWriter writer = new BinaryWriter(File.Open(supplierFile, FileMode.Create)))
        {
            writer.Write(suppliers.Count);
            foreach (Supplier s in suppliers)
            {
                writer.Write(s.Id);
                writer.Write(s.CompanyName);
                writer.Write(s.Address);
            }
        }
    }

    public List<Supplier> LoadSuppliers()
    {
        List<Supplier> list = new List<Supplier>();
        if (!File.Exists(supplierFile)) return list;

        using (BinaryReader reader = new BinaryReader(File.Open(supplierFile, FileMode.Open)))
        {
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                Supplier s = new Supplier();
                s.Id = reader.ReadInt32();
                s.CompanyName = reader.ReadString();
                s.Address = reader.ReadString();
                list.Add(s);
            }
        }
        return list;
    }
}

