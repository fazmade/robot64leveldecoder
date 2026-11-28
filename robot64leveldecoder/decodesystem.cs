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

                }
            }
            return thelevel;
        }
        public levelobject decode_lvlobj(string code)
        {
            uint objid = decode2chars(code.Substring(0, 2));
            levelobject decodedobject = new levelobject();
            decodedobject.objectid = objid;
            decodedobject.posx = decode2chars(code.Substring(2, 2));
            decodedobject.posy = decode2chars(code.Substring(4, 2));
            decodedobject.posz = decode2chars(code.Substring(6, 2));
            //decodedobject.scalex = decode2chars(code.Substring(8, 2));
            //decodedobject.scaley = decode2chars(code.Substring(10, 2));
            //decodedobject.scalez = decode2chars(code.Substring(12, 2));
            //decodedobject.rotx = decode2chars(code.Substring(14, 2));
            //decodedobject.roty = decode2chars(code.Substring(16, 2));
            //decodedobject.rotz = decode2chars(code.Substring(18, 2));
            //decodedobject.settings = code.Substring(20);
            return decodedobject;
        }
    }
    class a_level
    {
        public uint skyboxid;
        public List<levelobject> levelobjects;
    }
    class levelobject //special thanks to this singular reddit comment https://www.reddit.com/r/Robot64/s/SZxpKxWM9Q
    {
        public enum objecttype
        {
            basic,
            block,
            boolsetting,
            liquid,
            coloredblock,
            triplenumsetting,
            slideblock,
            neoblock,
            leafblock,
            buildblock,
            glassyblock,
            teleporter,
            honeycell,
            npc,
            brightblock
        }
        public virtual objecttype type { get { return objecttype.basic; } }
        public uint objectid;
        public uint posx, posy, posz;
        public virtual void decode(string code)
        {
            uint objid = decodesystem.decode2chars(code.Substring(0, 2));
            objectid = objid;
            posx = decodesystem.decode2chars(code.Substring(2, 2));
            posy = decodesystem.decode2chars(code.Substring(4, 2));
            posz = decodesystem.decode2chars(code.Substring(6, 2));
        }
    }
    class levelblock : levelobject
    {
        public override objecttype type { get { return objecttype.block; } }
        public uint scalex, scaley, scalez;
        public uint rotx, roty, rotz;
        public bool wallslide;
        public override void decode(string code)
        {
            uint objid = decodesystem.decode2chars(code.Substring(0, 2));
            objectid = objid;
            posx = decodesystem.decode2chars(code.Substring(2, 2));
            posy = decodesystem.decode2chars(code.Substring(4, 2));
            posz = decodesystem.decode2chars(code.Substring(6, 2));
        }
    }
}
