using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace robot64leveldecoder
{
    class decodesystem
    {
        private const string characterdigit = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
        public static int decodechar(char character) => characterdigit.IndexOf(character);
        public static char recodechar(int num) => characterdigit[num];
        public static int decode2chars(string twocharacters) => (decodechar(twocharacters[0]) * 64) + decodechar(twocharacters[1]);
        public static int decodenext1(ref string code)
        {
            int decoded = decodechar(code[0]);
            if (verbose)
                Console.WriteLine(code[0].ToString() + " " + decoded);
            code = code.Substring(1);
            return decoded;
        }
        public static int decodenext2(ref string code)
        {
            int decoded = decode2chars(code.Substring(0, 2));
            if (verbose)
                Console.WriteLine(code.Substring(0, 2) + " " + decoded);
            code = code.Substring(2);
            return decoded;
        }
        public static string recode2chars(int num) => characterdigit[num / 64].ToString() + characterdigit[num % 64];
        public static string[] noscalenames;
        public static string[] scalednames;
        public static string[] noscale2names;
        public static levelobject.optiontype[] noscaletypes;
        public static levelobject.optiontype[] scaledtypes;
        public static levelobject.optiontype[] noscale2types;
        public static bool verbose = false;
        public static bool rotationcheck = false;
        public static a_level decode_level(string code)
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
        public static string recode_level(a_level thelevel)
        {
            StringBuilder dabuilder = new StringBuilder();
            dabuilder.Append("~");
            dabuilder.Append(recodechar(thelevel.skyboxid));
            foreach (levelobject obg in thelevel.levelobjects)
            {
                dabuilder.Append("-");
                dabuilder.Append(obg.recode());
            }
            dabuilder.Append("-");
            return dabuilder.ToString();
        }
        public static string save_pr6l(a_level thelevel)
        {
            StringBuilder dabuilder = new StringBuilder();
            dabuilder.AppendLine("theme=" + thelevel.skyboxid);
            foreach (levelobject obg in thelevel.levelobjects)
            {
                dabuilder.AppendLine("-");
                dabuilder.Append(obg.savetxt());
            }
            return dabuilder.ToString();
        }
        public static a_level load_pr6l(string[] filelines)
        {
            a_level thelevel = new a_level();
            thelevel.skyboxid = int.Parse(filelines[0].Substring(6));

            levelobject newobject = null;
            for (int i = 1; i < filelines.Length; i++)
            {
                if (filelines[i] == "-")
                {
                    if (newobject != null)
                        thelevel.levelobjects.Add(newobject);
                    newobject = new levelobject();
                }
                else if (newobject != null)
                    newobject.loadtxtparameter(filelines[i]);
            }
            thelevel.levelobjects.Add(newobject);
            return thelevel;
        }
    }
    class a_level
    {
        public int skyboxid;
        public List<levelobject> levelobjects = new List<levelobject>();
    }
    class levelobject //Justaguywholooksatmyfavoriterobloxgameswikis aka Abnmostrosous03 is the GOAT https://robot-64.fandom.com/wiki/Level_Creator?commentId=4400000000000062584&replyId=4400000000000237645
    {
        public enum optiontype
        {
            noopt,
            abool, //blocks
            triplenum,
            npc,
            tele,
            doubool,
            triplenum_doubool,
            triplenum_tripool,
            triplenum_bool, //colorey block
            offset,
            offset_bool //liquiod
        }
        public static string[] optiontypenames = { "noopt", "abool", "triplenum", "npc", "tele", "doubool", "triplenum_doubool", "triplenum_tripool", "triplenum_bool", "offset", "offset_bool" };
        public string objectname;
        public int objectid;
        public optiontype myoptype;
        public int posx, posy, posz;
        public int sclx, scly, sclz;
        public int rotx, roty, rotz;
        public bool boolsetting, boolsetting2, boolsetting3;
        public int numsetA, numsetB, numsetC;
        public string textual;
        public void decode(string code)
        {
            if (decodesystem.verbose)
                Console.WriteLine(code);
            objectid = decodesystem.decodenext2(ref code);
            if (decodesystem.verbose)
                Console.WriteLine("position");
            posx = decodesystem.decodenext2(ref code) - 2048;
            posy = decodesystem.decodenext2(ref code) - 2048;
            posz = decodesystem.decodenext2(ref code) - 2048;
            if (decodesystem.verbose)
                Console.WriteLine("scale");
            sclx = decodesystem.decodenext2(ref code);
            scly = decodesystem.decodenext2(ref code);
            sclz = decodesystem.decodenext2(ref code);
            if (decodesystem.verbose)
                Console.WriteLine("rot");
            rotx = decodesystem.decodenext1(ref code) * 15;
            roty = decodesystem.decodenext1(ref code) * 15;
            rotz = decodesystem.decodenext1(ref code) * 15;
            if (!decodesystem.rotationcheck)
                deweirdrotation();
            if (decodesystem.verbose)
                Console.WriteLine("opt");
            if (objectid == 0)
            {
                myoptype = decodesystem.noscaletypes[sclx];
                objectname = decodesystem.noscalenames[sclx];
            }
            else if (objectid == 1)
            {
                myoptype = decodesystem.noscale2types[sclx];
                objectname = decodesystem.noscale2names[sclx];
            }
            else
            {
                myoptype = decodesystem.scaledtypes[objectid];
                objectname = decodesystem.scalednames[objectid];
            }
            switch (myoptype)
            {
                case optiontype.noopt:
                    break;
                case optiontype.abool:
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    break;
                case optiontype.npc:
                    textual = code;
                    break;
                case optiontype.tele:
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    numsetA = decodesystem.decodenext2(ref code);
                    break;
                case optiontype.doubool:
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    boolsetting2 = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum_doubool:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    boolsetting2 = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum_tripool:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    boolsetting2 = decodesystem.decodenext2(ref code) != 0;
                    boolsetting3 = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum_bool:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.offset:
                    numsetA = decodesystem.decodenext2(ref code);
                    if (numsetA > 100)
                        numsetA = -(numsetA - 100);
                    numsetB = decodesystem.decodenext2(ref code);
                    if (numsetB > 100)
                        numsetB = -(numsetB - 100);
                    numsetC = decodesystem.decodenext2(ref code);
                    if (numsetC > 100)
                        numsetC = -(numsetC - 100);
                    break;
                case optiontype.offset_bool:
                    numsetA = decodesystem.decodenext2(ref code);
                    if (numsetA > 100)
                        numsetA = 100 - numsetA;
                    numsetB = decodesystem.decodenext2(ref code);
                    if (numsetB > 100)
                        numsetB = 100 - numsetB;
                    numsetC = decodesystem.decodenext2(ref code);
                    if (numsetC > 100)
                        numsetC = 100 - numsetC;
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    break;
            }
            if (decodesystem.rotationcheck)
                testweirdrotation();
        }
        public string recode()
        {
            StringBuilder dabuilder = new StringBuilder();
            dabuilder.Append(decodesystem.recode2chars(objectid));
            dabuilder.Append(decodesystem.recode2chars(posx + 2048));
            dabuilder.Append(decodesystem.recode2chars(posy + 2048));
            dabuilder.Append(decodesystem.recode2chars(posz + 2048));
            dabuilder.Append(decodesystem.recode2chars(sclx));
            dabuilder.Append(decodesystem.recode2chars(scly));
            dabuilder.Append(decodesystem.recode2chars(sclz));
            reweirdrotation();
            dabuilder.Append(decodesystem.recodechar(rotx / 15));
            dabuilder.Append(decodesystem.recodechar(roty / 15));
            dabuilder.Append(decodesystem.recodechar(rotz / 15));
            deweirdrotation(); //revert it so it doesn't continue if it's already fine (probably better way but idc rn)
            switch (myoptype)
            {
                case optiontype.noopt:
                    break;
                case optiontype.abool:
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    break;
                case optiontype.triplenum:
                    dabuilder.Append(decodesystem.recode2chars(numsetA));
                    dabuilder.Append(decodesystem.recode2chars(numsetB));
                    dabuilder.Append(decodesystem.recode2chars(numsetC));
                    break;
                case optiontype.npc:
                    dabuilder.Append(textual);
                    break;
                case optiontype.tele:
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    dabuilder.Append(decodesystem.recode2chars(numsetA));
                    break;
                case optiontype.doubool:
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting2 ? 1 : 0));
                    break;
                case optiontype.triplenum_doubool:
                    dabuilder.Append(decodesystem.recode2chars(numsetA));
                    dabuilder.Append(decodesystem.recode2chars(numsetB));
                    dabuilder.Append(decodesystem.recode2chars(numsetC));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting2 ? 1 : 0));
                    break;
                case optiontype.triplenum_tripool:
                    dabuilder.Append(decodesystem.recode2chars(numsetA));
                    dabuilder.Append(decodesystem.recode2chars(numsetB));
                    dabuilder.Append(decodesystem.recode2chars(numsetC));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting2 ? 1 : 0));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting3 ? 1 : 0));
                    break;
                case optiontype.triplenum_bool:
                    dabuilder.Append(decodesystem.recode2chars(numsetA));
                    dabuilder.Append(decodesystem.recode2chars(numsetB));
                    dabuilder.Append(decodesystem.recode2chars(numsetC));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    break;
                case optiontype.offset:
                    if (numsetA < 0)
                        dabuilder.Append(decodesystem.recode2chars(100 - numsetA));
                    else
                        dabuilder.Append(decodesystem.recode2chars(numsetA));
                    if (numsetB < 0)
                        dabuilder.Append(decodesystem.recode2chars(100 - numsetB));
                    else
                        dabuilder.Append(decodesystem.recode2chars(numsetB));
                    if (numsetC < 0)
                        dabuilder.Append(decodesystem.recode2chars(100 - numsetC));
                    else
                        dabuilder.Append(decodesystem.recode2chars(numsetC));
                    break;
                case optiontype.offset_bool:
                    if (numsetA < 0)
                        dabuilder.Append(decodesystem.recode2chars(100-numsetA));
                    else
                        dabuilder.Append(decodesystem.recode2chars(numsetA));
                    if (numsetB < 0)
                        dabuilder.Append(decodesystem.recode2chars(100 - numsetB));
                    else
                        dabuilder.Append(decodesystem.recode2chars(numsetB));
                    if (numsetC < 0)
                        dabuilder.Append(decodesystem.recode2chars(100 - numsetC));
                    else
                        dabuilder.Append(decodesystem.recode2chars(numsetC));
                    dabuilder.Append(decodesystem.recode2chars(boolsetting ? 1 : 0));
                    break;
            }
            return dabuilder.ToString();
        }
        private void deweirdrotation()
        {
            if (rotx == 0 && roty == 0)
                rotx = 90; //that's how the game does it
            rotx -= 90; //set upright
            rotx = realmod360(rotx); //stay inside the rotation
            if (rotx > 180) //negative rotation, more easily readable
                rotx -= 360;
            if (roty > 180)
                roty -= 360;
            if (rotz > 180)
                rotz -= 360;
        }
        private void reweirdrotation()
        {
            rotx += 90; //set rightup
            rotx = realmod360(rotx); //remove negative numbers
            roty = realmod360(roty);
            rotz = realmod360(rotz);
            if (rotx == 0 && roty == 0 && rotz != 0) //prevent rotz from being ignored
                roty = 360;
        }
        private void testweirdrotation()
        {
            if (rotx == 0 && roty == 0 && rotz == 0)
                return;
            int srotx = rotx; int sroty = roty; int srotz = rotz;
            deweirdrotation();
            reweirdrotation();
            if (srotx != rotx || sroty != roty || srotz != rotz)
            {
                Console.WriteLine("~~-+~-~+~-+- FUCKED UP ROTTY! " + objectname);
                rotx = srotx; roty = sroty; rotz = srotz;
                Console.WriteLine(rotx + " " + roty + " " + rotz);

                if (rotx == 0 && roty == 0)
                    rotx = 90; //that's how the game does it
                Console.WriteLine(rotx);

                rotx -= 90;
                Console.WriteLine(rotx);

                if (rotx > 180)
                    rotx -= 360;
                if (roty > 180)
                    roty -= 360;
                if (rotz > 180)
                    rotz -= 360;
                Console.WriteLine(rotx + " " + roty + " " + rotz);

                Console.WriteLine("reweird");

                rotx += 90;
                Console.WriteLine(rotx);

                rotx = realmod360(rotx);
                roty = realmod360(roty);
                rotz = realmod360(rotz);
                Console.WriteLine(rotx + " " + roty + " " + rotz);
            }
        }
        private int realmod360(int num)
        {
            return ((num % 360) + 360) % 360;
        }
        public string savetxt()
        {
            StringBuilder dabuilder = new StringBuilder();
            dabuilder.AppendLine("object=" + objectname);
            dabuilder.AppendLine("posx=" + posx);
            dabuilder.AppendLine("posy=" + posy);
            dabuilder.AppendLine("posz=" + posz);
            if (objectid != 0 && objectid != 1)
            {
                dabuilder.AppendLine("sclx=" + sclx);
                dabuilder.AppendLine("scly=" + scly);
                dabuilder.AppendLine("sclz=" + sclz);
            }
            dabuilder.AppendLine("rotx=" + rotx);
            dabuilder.AppendLine("roty=" + roty);
            dabuilder.AppendLine("rotz=" + rotz);
            switch (myoptype)
            {
                case optiontype.noopt:
                    break;
                case optiontype.abool:
                    dabuilder.AppendLine("boolsetting=" + (boolsetting ? "yeah" : "nope"));
                    break;
                case optiontype.triplenum:
                case optiontype.offset:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetC=" + numsetC);
                    break;
                case optiontype.npc:
                    dabuilder.AppendLine("text=" + textual);
                    break;
                case optiontype.tele:
                    dabuilder.AppendLine("boolsetting=" + (boolsetting ? "yeah" : "nope"));
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    break;
                case optiontype.doubool:
                    dabuilder.AppendLine("boolsetting=" + (boolsetting ? "yeah" : "nope"));
                    dabuilder.AppendLine("boolsetting2=" + (boolsetting2 ? "yeah" : "nope"));
                    break;
                case optiontype.triplenum_doubool:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetC=" + numsetC);
                    dabuilder.AppendLine("boolsetting=" + (boolsetting ? "yeah" : "nope"));
                    dabuilder.AppendLine("boolsetting2=" + (boolsetting2 ? "yeah" : "nope"));
                    break;
                case optiontype.triplenum_tripool:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetC=" + numsetC);
                    dabuilder.AppendLine("boolsetting=" + (boolsetting ? "yeah" : "nope"));
                    dabuilder.AppendLine("boolsetting2=" + (boolsetting2 ? "yeah" : "nope"));
                    dabuilder.AppendLine("boolsetting3=" + (boolsetting3 ? "yeah" : "nope"));
                    break;
                case optiontype.triplenum_bool:
                case optiontype.offset_bool:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetC=" + numsetC);
                    dabuilder.AppendLine("boolsetting=" + (boolsetting ? "yeah" : "nope"));
                    break;
            }
            return dabuilder.ToString();
        }
        private void updatedatafromname()
        {
            if (decodesystem.noscalenames.Contains(objectname))
            {
                objectid = 0;
                sclx = Array.IndexOf(decodesystem.noscalenames, objectname);
                myoptype = decodesystem.noscaletypes[sclx];
            }
            else if (decodesystem.scalednames.Contains(objectname))
            {
                objectid = Array.IndexOf(decodesystem.scalednames, objectname);
                myoptype = decodesystem.scaledtypes[objectid];
            }
            else if (decodesystem.noscale2names.Contains(objectname))
            {
                objectid = 1;
                sclx = Array.IndexOf(decodesystem.noscale2names, objectname);
                myoptype = decodesystem.noscale2types[sclx];
            }
        }
        public void loadtxtparameter(string line)
        {
            if (line.StartsWith("object="))
            {
                objectname = line.Substring(7);
                updatedatafromname();
            }
            //position
            else if (line.StartsWith("posx="))
                posx = int.Parse(line.Substring(5));
            else if (line.StartsWith("posy="))
                posy = int.Parse(line.Substring(5));
            else if (line.StartsWith("posz="))
                posz = int.Parse(line.Substring(5));
            //scale
            else if (line.StartsWith("sclx="))
                sclx = int.Parse(line.Substring(5));
            else if (line.StartsWith("scly="))
                scly = int.Parse(line.Substring(5));
            else if (line.StartsWith("sclz="))
                sclz = int.Parse(line.Substring(5));
            //rotation
            else if (line.StartsWith("rotx="))
                rotx = int.Parse(line.Substring(5));
            else if (line.StartsWith("roty="))
                roty = int.Parse(line.Substring(5));
            else if (line.StartsWith("rotz="))
                rotz = int.Parse(line.Substring(5));
            //booleans
            else if (line.StartsWith("boolsetting="))
                boolsetting = line.Substring(12) == "yeah";
            else if (line.StartsWith("boolsetting2="))
                boolsetting2 = line.Substring(13) == "yeah";
            else if (line.StartsWith("boolsetting3="))
                boolsetting3 = line.Substring(13) == "yeah";
            //numerical settings
            else if (line.StartsWith("numsetA="))
                numsetA = int.Parse(line.Substring(8));
            else if (line.StartsWith("numsetB="))
                numsetB = int.Parse(line.Substring(8));
            else if (line.StartsWith("numsetC="))
                numsetC = int.Parse(line.Substring(8));
            //text
            else if (line.StartsWith("text="))
                textual = line.Substring(5);
            else
                Console.WriteLine("unrecognized parameter " + line);
        }
    }
}
