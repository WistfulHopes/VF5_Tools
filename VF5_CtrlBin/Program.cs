using VF5_CtrlBin;

if (args.Length == 0)
{
    Console.WriteLine("VF5_CtrlBin <input>");
}

var file = File.ReadAllBytes(args[0]);

var magic = BitConverter.ToUInt32(file, 0);
if (magic != 4282663747)
{
    Console.WriteLine("Invalid magic number");
    return;
}

var output = "[code]\n\n";

var codeStart = BitConverter.ToUInt32(file, 4);
var instrCount = BitConverter.ToUInt32(file, 8);
var entryPoint = BitConverter.ToUInt32(file, 12);
var dataStart = BitConverter.ToUInt32(file, 16);
var dataSize = BitConverter.ToUInt32(file, 20);

for (var i = 0; i < instrCount; i++)
{
    var opcode = (OpCode)file[codeStart + i * 8];
    var register = file[codeStart + i * 8 + 1];
    var address = BitConverter.ToUInt32(file, (int)(codeStart + i * 8 + 4));
    
    if (i == entryPoint) output += "[entrypoint]\n";
    output += $"[instr {i}]\n";
    
    var instruction = new Instruction(opcode, register, address);
    output += instruction;
}

output += "\n[data]\n\n";

for (var i = 0; i < dataSize; i += 4)
{
    output += BitConverter.ToSingle(file, (int)(dataStart + i)) + "\n";
}

File.WriteAllText(string.Concat(args[0].AsSpan(0, args[0].Length - 4), ".txt"), output);