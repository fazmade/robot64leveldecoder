using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace robot64leveldecoder
{
    class decodesystem
    {
        private const string characterdigit = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
        public static uint decodechar(char character) => (uint)characterdigit.IndexOf(character);
        public static char recodechar(uint num) => characterdigit[(int)num];
        public static uint decode2chars(string twocharacters) => (decodechar(twocharacters[0]) * 64) + decodechar(twocharacters[1]);
        public static string recode2chars(uint num) => characterdigit[(int)(num / 64)].ToString() + characterdigit[(int)(num % 64)];
        public static uint[] coloredblockids; //i don't feel like converting all of these manually so they're in convertdata.txt
        public static string[] noscalenames;
        public static string[] scalednames;
        public static string[] lessscalenames;
        public a_level decode_level(string code)
        {
            a_level thelevel = new a_level();
            thelevel.skyboxid = decodechar(code[1]);
            string[] parts = code.Split('-');
            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i];
                if (part != string.Empty)
                {
                    levelobject decodedobject = new levelobject();
                    decodedobject.decode(part);
                    thelevel.levelobjects.Add(decodedobject);
                }
            }
            return thelevel;
        }
    }
    class a_level
    {
        public uint skyboxid;
        public List<levelobject> levelobjects;
    }
    class levelobject //Justaguywholooksatmyfavoriterobloxgameswikis aka Abnmostrosous03 is the GOAT https://robot-64.fandom.com/wiki/Level_Creator?commentId=4400000000000062584&replyId=4400000000000237645
    {
        public string objectname;
        public uint objectid;
        public int posx, posy, posz;
        public uint sclx, scly, sclz;
        public uint rotx, roty, rotz;
        public bool boolsetting, boolsetting2, boolsetting3;
        public uint numsetA, numsetB, numsetC;
        public string textual;
        public void decode(string code)
        {
            Console.WriteLine(code);
            objectid = decodesystem.decode2chars(code.Substring(0, 2));
            posx = (int)decodesystem.decode2chars(code.Substring(2, 2)) - 2048;
            posy = (int)decodesystem.decode2chars(code.Substring(4, 2)) - 2048;
            posz = (int)decodesystem.decode2chars(code.Substring(6, 2)) - 2048;
            sclx = decodesystem.decode2chars(code.Substring(8, 2));
            scly = decodesystem.decode2chars(code.Substring(10, 2));
            sclz = decodesystem.decode2chars(code.Substring(12, 2));
            rotx = decodesystem.decode2chars(code.Substring(14, 2));
            roty = decodesystem.decode2chars(code.Substring(16, 2));
            rotz = decodesystem.decode2chars(code.Substring(18, 2));
            objectname = decodesystem.scalednames[sclx];
            switch (objectid)
            {
                case 0:
                    switch (sclx)
                    {
                        case 3: //AD = candy
                        case 15: //AP = island
                        case 16: //AQ = big island
                        case 29: //Ad = cactus
                            boolsetting = decodesystem.decodechar(code[20]) != 0; //check if 2 or 1
                            break;
                        case 5: //AF = pole
                        case 13: //AN = crayon
                            numsetA = decodesystem.decode2chars(code.Substring(20, 2));
                            numsetB = decodesystem.decode2chars(code.Substring(22, 2));
                            numsetC = decodesystem.decode2chars(code.Substring(24, 2));
                            break;
                        case 36: //Ak = sheldon sign
                        case 37:
                        case 38:
                        case 39:
                        case 40:
                        case 41: //Ap = "J;?{%Q
                            textual = code.Substring(20);
                            break;
                        case 44: //As = teleporter
                            boolsetting = decodesystem.decodechar(code[20]) != 0; //check if 2 or 1
                            numsetA = decodesystem.decode2chars(code.Substring(22, 2));
                            break;
                    }
                    objectname = decodesystem.noscalenames[sclx];
                    break;
                case 1:
                    switch (sclx)
                    {
                        case 4: //AE = metal roller
                        case 8: //AI = platform
                        case 14: //AO = chompin dude
                            numsetA = decodesystem.decode2chars(code.Substring(20, 2));
                            numsetB = decodesystem.decode2chars(code.Substring(22, 2));
                            numsetC = decodesystem.decode2chars(code.Substring(24, 2));
                            break;
                    }
                    objectname = decodesystem.lessscalenames[sclx];
                    break;
                case 9: //AJ = slippy block
                    boolsetting = decodesystem.decodechar(code[20]) != 0; //check if 2 or 1
                    boolsetting2 = decodesystem.decodechar(code[22]) != 0; //check if 2 or 1
                    break;
                case 10: //AK = neo block
                case 31: //Af = glassy block
                    numsetA = decodesystem.decode2chars(code.Substring(20, 2));
                    numsetB = decodesystem.decode2chars(code.Substring(22, 2));
                    numsetC = decodesystem.decode2chars(code.Substring(24, 2));
                    boolsetting = decodesystem.decodechar(code[26]) != 0; //check if 2 or 1
                    boolsetting2 = decodesystem.decodechar(code[28]) != 0; //check if 2 or 1
                    break;
                case 18: //AS = bright block
                    numsetA = decodesystem.decode2chars(code.Substring(20, 2));
                    numsetB = decodesystem.decode2chars(code.Substring(22, 2));
                    numsetC = decodesystem.decode2chars(code.Substring(24, 2));
                    boolsetting = decodesystem.decodechar(code[26]) != 0; //check if 2 or 1
                    boolsetting2 = decodesystem.decodechar(code[28]) != 0; //check if 2 or 1
                    boolsetting3 = decodesystem.decodechar(code[30]) != 0; //check if 2 or 1
                    break;
                case 34: //Ai = leaf block
                case 37: //Al = build block
                case 38: //Am = honey block
                    boolsetting = decodesystem.decodechar(code[20]) != 0; //check if 2 or 1
                    boolsetting2 = decodesystem.decodechar(code[22]) != 0; //check if 2 or 1
                    break;
                case 15: //AP = honey
                case 39: //An = gravity sphere
                case 40:
                case 41:
                case 42:
                case 43:
                case 44: //An = gravity custom
                    break;
                default: //blocks
                    if (decodesystem.coloredblockids.Contains(objectid))
                    {
                        numsetA = decodesystem.decode2chars(code.Substring(20, 2));
                        numsetB = decodesystem.decode2chars(code.Substring(22, 2));
                        numsetC = decodesystem.decode2chars(code.Substring(24, 2));
                        boolsetting = decodesystem.decodechar(code[26]) != 0; //check if 2 or 1
                    }
                    else
                        boolsetting = decodesystem.decodechar(code[20]) != 0; //check if 2 or 1
                    break;
            }
            //aaaa
        }
        public string gettxt()
        {
            StringBuilder dabuilder = new StringBuilder();
            dabuilder.AppendLine("object=" + objectname);
            dabuilder.AppendLine("posx=" + posx);
            dabuilder.AppendLine("posy=" + posy);
            dabuilder.AppendLine("posz=" + posz);
            dabuilder.AppendLine("sclx=" + sclx);
            dabuilder.AppendLine("scly=" + scly);
            dabuilder.AppendLine("sclz=" + sclz);
            dabuilder.AppendLine("rotx=" + rotx);
            dabuilder.AppendLine("roty=" + roty);
            dabuilder.AppendLine("rotz=" + rotz);
            return dabuilder.ToString();
        }
    }
}
