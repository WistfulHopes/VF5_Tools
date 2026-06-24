namespace VF5_CtrlBin;

public enum OpCode
{
    OpNop = 0x0,
    OpCassgn = 0x1,
    OpAssgn = 0x2,
    OpDassgn = 0x3,
    OpAdd = 0x4,
    OpDadd = 0x5,
    OpAddi = 0x6,
    OpSub = 0x7,
    OpDsub = 0x8,
    OpSubi = 0x9,
    OpMul = 0xa,
    OpDmul = 0xb,
    OpMuli = 0xc,
    OpDiv = 0xd,
    OpDdiv = 0xe,
    OpDivi = 0xf,
    OpMod = 0x10,
    OpModi = 0x11,
    OpBand = 0x12,
    OpBandi = 0x13,
    OpBor = 0x14,
    OpBori = 0x15,
    OpAnd = 0x16,
    OpOr = 0x17,
    OpShl = 0x18,
    OpShli = 0x19,
    OpShr = 0x1a,
    OpShri = 0x1b,
    OpCsign = 0x1c,
    OpDcsign = 0x1d,
    OpComp = 0x1e,
    OpDcomp = 0x1f,
    OpCompi = 0x20,
    OpCopy = 0x21,
    OpCpush = 0x22,
    OpPush = 0x23,
    OpDpush = 0x24,
    OpPushi = 0x25,
    OpCrval = 0x26,
    OpRval = 0x27,
    OpDrval = 0x28,
    OpRemove = 0x29,
    OpCpop = 0x2a,
    OpPop = 0x2b,
    OpDpop = 0x2c,
    OpSetfr = 0x2d,
    OpIncfr = 0x2e,
    OpDecfr = 0x2f,
    OpIntdbl = 0x30,
    OpDblint = 0x31,
    OpJump = 0x32,
    OpBlt = 0x33,
    OpBle = 0x34,
    OpBeq = 0x35,
    OpBne = 0x36,
    OpBge = 0x37,
    OpBgt = 0x38,
    OpCall = 0x39,
    OpRet = 0x3a,
    OpHalt = 0x3b,
    OpInput = 0x3c,
    OpOutput = 0x3d,
    OpOutstr = 0x3e,
    OpCallPse = 0x3f,
    OpFuncSt = 0x40,
    OpFuncEd = 0x41,
    OpNfuncSt = 0x42,
    OpNfuncEd = 0x43,
    OpNodeCall = 0x44,
    OpNodeRet = 0x45,
    OpNodeHalt = 0x46,
    OpcodeMax = 0x47
}

public class Instruction(OpCode opcode, byte register, uint address)
{
    public OpCode OpCode = opcode;
    public byte Register = register;
    public uint Address = address;

    public override string ToString()
    {

        string disasm = "";
        if ((Register & 1) != 0) disasm += "[reg] ";
        
        switch (OpCode)
        {
            case OpCode.OpNop:
                disasm += "[nop]";
                break;
            case OpCode.OpCassgn:
                disasm += "dseg[sp - 1] = (c)sp" ;
                break;
            case OpCode.OpAssgn:
                disasm += "dseg[sp - 1] = sp";
                break;
            case OpCode.OpDassgn:
                disasm += "dseg[sp - 1] = (d)sp";
                break;
            case OpCode.OpAdd:
                disasm += "sp - 1 + sp";
                break;
            case OpCode.OpDadd:
                disasm += "sp - 1 + (d)sp";
                break;
            case OpCode.OpAddi:
                disasm += "sp - 1 + " + Address;
                break;
            case OpCode.OpSub:
                disasm += "sp - 1 - sp";
                break;
            case OpCode.OpDsub:
                disasm += "sp - 1 - (d)sp";
                break;
            case OpCode.OpSubi:
                disasm += "sp - 1 - " + Address;
                break;
            case OpCode.OpMul:
                disasm += "sp - 1 * sp";
                break;
            case OpCode.OpDmul:
                disasm += "sp - 1 * (d)sp";
                break;
            case OpCode.OpMuli:
                disasm += "sp - 1 * (i)" + Address;
                break;
            case OpCode.OpDiv:
                disasm += "sp - 1 / sp";
                break;
            case OpCode.OpDdiv:
                disasm += "sp - 1 / (d)sp";
                break;
            case OpCode.OpDivi:
                disasm += "sp - 1 / (i)" + Address;
                break;
            case OpCode.OpMod:
                disasm += "sp - 1 % sp";
                break;
            case OpCode.OpModi:
                disasm += "sp - 1 % (i)" + Address;
                break;
            case OpCode.OpBand:
                disasm += "sp - 1 & sp";
                break;
            case OpCode.OpBandi:
                disasm += "sp - 1 & (i)" + Address;
                break;
            case OpCode.OpBor:
                disasm += "sp - 1 | sp";
                break;
            case OpCode.OpBori:
                disasm += "sp - 1 | (i)" + Address;
                break;
            case OpCode.OpAnd:
                disasm += "sp - 1 && sp";
                break;
            case OpCode.OpOr:
                disasm += "sp - 1 || sp";
                break;
            case OpCode.OpShl:
                disasm += "sp - 1 << sp";
                break;
            case OpCode.OpShli:
                disasm += "sp - 1 << (i)" + Address;
                break;
            case OpCode.OpShr:
                disasm += "sp - 1 >> sp";
                break;
            case OpCode.OpShri:
                disasm += "sp - 1 >> (i)" + Address;
                break;
            case OpCode.OpCsign:
                disasm += "sp - 1 -' sp";
                break;
            case OpCode.OpDcsign:
                disasm += "sp - 1 -' (i)" + Address;
                break;
            case OpCode.OpComp:
                disasm += "comp sp";
                break;
            case OpCode.OpDcomp:
                disasm += "dcomp sp";
                break;
            case OpCode.OpCompi:
                disasm += "comp " + Address;
                break;
            case OpCode.OpCopy:
                disasm += "copy sp";
                break;
            case OpCode.OpCpush:
                disasm += "cpush sp, " + Address;
                break;
            case OpCode.OpPush:
                disasm += "push sp, " + Address;
                break;
            case OpCode.OpDpush:
                disasm += "dpush sp, " + Address;
                break;
            case OpCode.OpPushi:
                disasm += "pushi sp, " + (int)Address;
                break;
            case OpCode.OpCrval:
                disasm += "crval " + (int)Address;
                break;
            case OpCode.OpRval:
                disasm += "rval " + (int)Address;
                break;
            case OpCode.OpDrval:
                disasm += "drval " + (int)Address;
                break;
            case OpCode.OpRemove:
                disasm += "remove";
                break;
            case OpCode.OpCpop:
                disasm += "cpop " + Address;
                break;
            case OpCode.OpPop:
                disasm += "pop " + Address;
                break;
            case OpCode.OpDpop:
                disasm += "dpop " + Address;
                break;
            case OpCode.OpSetfr:
                disasm += "setfr " + Address;
                break;
            case OpCode.OpIncfr:
                disasm += "++fr " + Address;
                break;
            case OpCode.OpDecfr:
                disasm += "--fr " + Address;
                break;
            case OpCode.OpIntdbl:
                disasm += "int-dbl";
                break;
            case OpCode.OpDblint:
                disasm += "dbl-int";
                break;
            case OpCode.OpJump:
                disasm += "jump " + Address;
                break;
            case OpCode.OpBlt:
                disasm += "sp < 0 ? " + Address;
                break;
            case OpCode.OpBle:
                disasm += "sp <= 0 ? " + Address;
                break;
            case OpCode.OpBeq:
                disasm += "sp == 0 ? " + Address;
                break;
            case OpCode.OpBne:
                disasm += "sp != 0 ? " + Address;
                break;
            case OpCode.OpBge:
                disasm += "sp >= 0 ? " + Address;
                break;
            case OpCode.OpBgt:
                disasm += "sp > 0 ? " + Address;
                break;
            case OpCode.OpCall:
                disasm += "call " + Address;
                break;
            case OpCode.OpRet:
                disasm += "ret";
                break;
            case OpCode.OpHalt:
                disasm += "halt";
                break;
            case OpCode.OpInput:
                disasm += "input";
                break;
            case OpCode.OpOutput:
                disasm += "output";
                break;
            case OpCode.OpOutstr:
                disasm += "outstr";
                break;
            case OpCode.OpCallPse:
                disasm += "call_pse " + Address;
                break;
            case OpCode.OpFuncSt:
                disasm += "\nfunc_st";
                break;
            case OpCode.OpFuncEd:
                disasm += "func_ed";
                break;
            case OpCode.OpNfuncSt:
                disasm += "\nnfunc_st";
                break;
            case OpCode.OpNfuncEd:
                disasm += "nfunc_ed";
                break;
            case OpCode.OpNodeCall:
                disasm += "node_call " + Address;
                break;
            case OpCode.OpNodeRet:
                disasm += "node_ret " + Address;
                break;
            case OpCode.OpNodeHalt:
                disasm += "node_halt " + Address;
                break;
            case OpCode.OpcodeMax:
            default:
                throw new ArgumentOutOfRangeException();
        }

        return disasm + "\n";
    }
}