using XRL;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Anatomy;
using System.Collections.Generic;
using System;

[PlayerMutator]
public class SwapKeyNewGameMutator : IPlayerMutator
{
    public void mutate(GameObject Player) => Player.RequirePart<SwapPrimaryLimbHotkey>();
}

[HasCallAfterGameLoadedAttribute]
public static class SwapKeyLoadGameMutator
{
    [CallAfterGameLoadedAttribute]
    public static void MyLoadGameCallback() => The.Player?.RequirePart<SwapPrimaryLimbHotkey>();
}

namespace XRL.World.Parts
{
    [Serializable]
    public class SwapPrimaryLimbHotkey : IPart
    {
        const string CMDBCKWRD = "Cmd_SPLHB";
        const string CMDFRWRD = "Cmd_SPLH";
        const string LIMB = "Hand";
        const string wpnLabel = "{{R|Weapon: }}";
        const string handLabel = "{{G|Primary: }}";
        BodyPart[] Hands;
        int index = 0;
        public override bool WantEvent(int ID, int Cascade)
        {
            if (ID == PooledEvent<AfterPlayerBodyChangeEvent>.ID || ID == PooledEvent<CommandEvent>.ID)
                return true;
            return base.WantEvent(ID, Cascade);
        }
        public override bool HandleEvent(AfterPlayerBodyChangeEvent E)
        {
            if (E.OldBody == ParentObject)
                E.OldBody.RemovePart(this);
            E.NewBody?.RequirePart<SwapPrimaryLimbHotkey>();
            return base.HandleEvent(E);
        }
        public override bool HandleEvent(CommandEvent E)
        {
            if (E.Command == CMDFRWRD)
            {
                CheckCache();
                var selected = NextHand();
                Message(selected.Name, selected.GetWeapon()?.DisplayName);
            }
            if (E.Command == CMDBCKWRD) 
            {
                CheckCache();
                var selected = LastHand();
                Message(selected.Name, selected.GetWeapon()?.DisplayName);
            }
            return base.HandleEvent(E);
        }
        static void Message(string hand, string weapon)
        {
            string wpn = weapon == null ? null : $" {wpnLabel}{weapon}";
            AddPlayerMessage($"{handLabel}{hand}{wpn}.");
        }
        BodyPart LastHand()
        {
            index--;
            if (index < 0)
                index = Hands.Length - 1;
            return ReturnHand(index);
        }

        BodyPart NextHand()
        {
            index++;
            if (index >= Hands.Length)
                index = 0;
            return ReturnHand(index);
        }

        BodyPart ReturnHand(int index)
        {
            BodyPart selected = Hands[index];
            selected.SetAsPreferredDefault(true);
            return selected;
        }

        void UpdateCache(List<BodyPart> Parts, int count)
        {
            int index = 0;
            Hands = new BodyPart[count];
            for (int i = 0; i < Parts.Count; i++)
            {
                var part = Parts[i];
                if (part?.Type == LIMB)
                {
                    Hands[index] = part;
                    index++;
                }
                if (index >= Hands.Length)
                    break;
            }
        }

        void CheckCache()
        {
            int count = 0;
            List<BodyPart> Parts = ParentObject.Body.GetParts(false);
            for (int i = 0; i < Parts.Count; i++)
            {
                var part = Parts[i];
                if (part?.Type == LIMB)
                    count++; 
            }
            if (count != Hands?.Length)
                UpdateCache(Parts, count);
        }
    }
}