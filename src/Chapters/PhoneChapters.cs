using System.Collections.Generic;
using RoomOfDepressionAccess.Speech;
using UnityEngine;

namespace RoomOfDepressionAccess
{
    // Moon's phone: a list of chats, the messages in each, and the replies she could send.
    internal abstract class PhoneChapter : Chapter
    {
        protected abstract RODPhone Phone { get; }
        private int _count, _lines, _seenAnswers; private float _answersAt; private bool _chat, _answers; private int _contact;
        private readonly HashSet<int> _new = new HashSet<int>(); private readonly List<int> _order = new List<int>();
        public override string Title => "Moon's phone.";
        public override string Help => "Up and down: go through the chats, or through the messages in a chat. Enter: open a chat, or answer.\nBackspace: back to the list of chats.\ni: who's waiting for an answer.";
        public override string Look() => "Moon's phone, with " + (Phone.currentViewingContact != null ? "an open chat. The other's messages are on the left, Moon's own on the right." : "a list of chats, each with a round picture and the last message.");
        private static string Name(int id) => Ui.Loc("ch" + id, "someone");
        private static string Body(ClassHelper.Message m) => Tell.Plain(Ui.Loc(m.content, m.content));
        private List<ClassHelper.Message> Chat(ClassHelper.Contact c)
        {
            var l = new List<ClassHelper.Message>(); foreach (var m in Phone.currentMessageData) if (m.contactId == c.contactId) l.Add(m);
            return l;
        }
        private bool Waiting(ClassHelper.Contact c) { var l = Chat(c); return l.Count > 0 && Phone.IsCanRespond(l[l.Count - 1].dialogId, l[l.Count - 1].uid); }
        private static string Line(ClassHelper.Message m, bool time = true) => (m.isSelf ? "Moon" : Name(m.chId)) + ": " + Tell.Stop(Body(m)) + (time && m.time != null ? " " + Tell.Plain(Ui.Loc(m.time, m.time)) : "");
        public override void Enter() { base.Enter(); _count = Phone.currentMessageData.Count; _chat = _answers = false; _new.Clear(); _order.Clear(); }
        protected List<RODPhoneAnswer> Answers()
        {
            var l = new List<RODPhoneAnswer>(); if (!Phone.answerCanvas.activeInHierarchy) return l;
            foreach (var a in Phone.answerCanvas.GetComponentsInChildren<RODPhoneAnswer>()) l.Add(a);
            return l;
        }
        // Something other than an answer is left to do in this chat.
        protected virtual string Todo(List<ClassHelper.Message> chat) => "";
        protected virtual Item Extra(ClassHelper.Message m) => null;
        public override List<Item> Items()
        {
            var p = Phone; var l = new List<Item>(); var now = p.currentViewingContact;
            if (now == null)
            {
                foreach (var c in p.SortedContactList())
                {
                    var x = c; l.Add(new Item(() => { var ms = Chat(x); return Name(x.contactId) + (_new.Contains(x.contactId) ? ", new" : "") + (Waiting(x) ? ", waiting for an answer" : "") + Todo(ms) + ". " + (ms.Count > 0 ? Line(ms[ms.Count - 1]) : ""); }, () => { _new.Remove(x.contactId); p.ClickToContact(x.contactId); }));
                }
                return l;
            }
            foreach (var m in Chat(now)) { var x = m; l.Add(Extra(x) ?? new Item(() => Line(x))); }
            var a = Answers();
            if (a.Count > 0) for (int i = 0; i < a.Count; i++) { var x = a[i]; string no = a.Count > 1 ? "Answer " + (i + 1) + " of " + a.Count + ": " : "Answer: "; l.Add(new Item(() => no + Body(x.message), x.Clicked)); }
            else if (p.textBox.activeInHierarchy) l.Add(new Item("Write an answer", () => p.ClickTextBox()));
            return l;
        }
        public override string Status()
        {
            var l = new List<string>(); foreach (var c in Phone.contactData) if (Chat(c).Count > 0 && Waiting(c)) l.Add(Name(c.contactId));
            string s = l.Count > 0 ? "Waiting for an answer: " + string.Join(", ", l) + "." : "Nobody is waiting for an answer.";
            foreach (var c in Phone.contactData) if (Todo(Chat(c)).Length > 0) s += " " + Name(c.contactId) + " sent a link: open the chat, and press Enter on that message.";
            return s;
        }
        public override void Tick()
        {
            var p = Phone; var d = p.currentMessageData;
            if (d.Count < _count) _count = d.Count;
            var now = p.currentViewingContact;
            for (; _count < d.Count; _count++)
            {
                var m = d[_count]; bool here = now != null && now.contactId == m.contactId;
                if (m.isSelf) { Story.Last = Line(m, false); Tell.Queue(Story.Last); continue; }
                if (!here) _new.Add(m.contactId);
                Sounds.Play(Sounds.High, here ? 0f : 0.6f, 1.2f, 0.5f); Story.Last = Line(m, false); Tell.Queue((here ? "" : "New message. ") + Story.Last);
            }
            // A message that arrives in the open chat pushes the answers down; the player stays on the one they had chosen.
            int lines = now != null ? Chat(now).Count : 0;
            if (now != null && _chat && now.contactId == _contact && lines > _lines && Nav.Now == this && Nav.Index >= _lines) Nav.Index += lines - _lines;
            _lines = lines;
            bool chat = now != null; int id = chat ? now.contactId : 0;
            if (chat != _chat || chat && id != _contact)
            {
                _chat = chat; _contact = id; _answers = false; var l = Items(); Nav.Index = chat ? l.Count - 1 : 0;
                Tell.Queue(chat ? "Chat with " + Name(id) + ". " + (l.Count > 0 ? Nav.Say(l) : "") : l.Count > 0 ? "Chats. " + Nav.Say(l) : "Chats.");
            }
            // A new message moves its chat to the top of the list; the player stays on the chat they had chosen.
            if (chat) _order.Clear();
            else
            {
                var o = new List<int>(); foreach (var c in p.SortedContactList()) o.Add(c.contactId);
                if (_order.Count > 0 && Nav.Now == this && Nav.Index < _order.Count) { int i = o.IndexOf(_order[Nav.Index]); if (i >= 0) Nav.Index = i; }
                _order.Clear(); _order.AddRange(o);
            }
            // The game shows the answers one after another; tell of them when all are there.
            int n = Answers().Count; if (n != _seenAnswers) { _seenAnswers = n; _answersAt = Time.time; }
            if (n == 0) _answers = false;
            else if (!_answers && Time.time - _answersAt > 0.45f) { _answers = true; var l = Items(); Nav.Index = l.Count - n; Tell.Queue((n > 1 ? "Choose one of " + n + " answers. " : "Choose an answer. ") + Nav.Say(l)); }
        }
        public override void Back() { if (Phone.currentViewingContact != null) Phone.BackToContactList(); }
    }

    // Illness: everybody asks how Moon is.
    internal sealed class Chapter11 : PhoneChapter
    {
        protected override int Id => 11;
        protected override RODPhone Phone => Main.Cast<Stage10Main>().phone;
    }

    // Care: the friends from the hospital write. One of them sends a self-test.
    internal sealed class Chapter14 : PhoneChapter
    {
        protected override int Id => 14;
        private Stage13Main S => Main.Cast<Stage13Main>();
        protected override RODPhone Phone => S.phone;
        private bool _web, _end, _pop;
        private string Intro() { var t = S.page1.transform.Find("Text"); string s = t != null ? Tell.Plain(Ui.TextOf(t.gameObject)) : ""; return s.Length > 0 ? Tell.Stop(s) : "A test about the last two weeks. Tick what's true."; }
        private bool Web => Shown(S.page1) || Shown(S.page2);
        private bool Pop => Shown(S.dontBurderScreen);
        public override string Help => Web ? "Up and down: go through the questions. Enter: tick or untick one." : base.Help;
        public override string Look() => Pop ? Pictures.Of(S.dontBurderImage.sprite != null ? S.dontBurderImage.sprite.name : "") : Web ? "A web page on the phone, with a list of questions and a circle to tick beside each." : base.Look();
        protected override string Todo(List<ClassHelper.Message> chat) => !S.testComplete && chat.Exists(m => !m.isSelf && Ui.Loc(m.content, "").Contains("http")) ? ", sent a link" : "";
        protected override Item Extra(ClassHelper.Message m)
        {
            if (m.isSelf || !Ui.Loc(m.content, "").Contains("http")) return null;
            return new Item(() => Name13(m) + (S.testComplete ? "" : " Press Enter to open the link."), () => { if (!S.testComplete) S.ShowWeb(); });
        }
        private static string Name13(ClassHelper.Message m) => Ui.Loc("ch" + m.chId, "someone") + ": " + Tell.Stop(Tell.Plain(Ui.Loc(m.content, "")));
        public override List<Item> Items()
        {
            var s = S; if (Pop) return new List<Item>(); if (!Web) return base.Items();
            var l = new List<Item>();
            if (Shown(s.page1))
            {
                foreach (var q in s.ItemListt) { var x = q; l.Add(new Item(() => Tell.Stop(Text(x)) + (x.isTrue ? " Ticked." : " Not ticked."), () => { x.RatioClick(); Tell.Now(x.isTrue ? "Ticked." : "Unticked."); })); }
                l.Add(new Item("Next page", () => s.NextPageButton()));
            }
            else { l.Add(new Item(Result)); l.Add(new Item("Close the test", () => s.EndButton())); }
            return l;
        }
        private static string Text(SS1Ratio q) { string a = q.title != null ? Tell.Plain(q.title.text) : "", b = q.text != null ? Tell.Plain(q.text.text) : ""; return b.Length > 0 && b != a ? (a.Length > 0 ? a + ": " + b : b) : a; }
        private string Result()
        {
            int n = 0; foreach (var q in S.ItemListt) if (q.isTrue) n++;
            return "Your result: " + n + " of " + S.ItemListt.Count + ". " + Ui.TextOf(S.page2);
        }
        public override void Enter() { base.Enter(); _web = _end = _pop = false; }
        public override void Tick()
        {
            var s = S; bool pop = Pop;
            if (pop && !_pop) { _pop = true; if (Settings.Describe.On) Tell.Queue(Look()); }
            if (pop) return; // the phone is put aside meanwhile
            if (_pop && Phone.currentViewingContact == null) _pop = false; // left the chat meanwhile
            if (_pop && Phone.currentViewingContact != null && Phone.textBox.activeInHierarchy) { _pop = false; base.Tick(); var b = Items(); Nav.Index = b.Count - 1; Tell.Queue("The phone again. " + Nav.Say(b)); return; }
            if (Web) { bool end = Shown(s.page2); if (!_web || end != _end) { _web = true; _end = end; Nav.Index = 0; var l = Items(); Tell.Queue((end ? "" : Intro() + " ") + Nav.Say(l)); } return; }
            _web = false; base.Tick();
        }
    }
}
