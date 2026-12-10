using UnityEngine;
using TMPro;
using System;
public class DialogManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogText;
    [SerializeField] private GameObject dialogObject;
    [SerializeField] private AudioSource dialogSource;
    [SerializeField] private AudioClip[] introLines;
    [SerializeField] private AudioClip[] dialogLines;
    [SerializeField] private Animator dialogTextAnim;
    [SerializeField] private ArtManager am;
    public string playerName;
    private bool prevFinished = true;
    private float startTime;
    private float endTime;
    private int talkStage = 0;
    private int currentId = 0;
    private int soundId = 0;
    void Start()
    {
        dialogText.text = "";
        dialogObject.SetActive(false);
    }
    void Update()
    {
        if(talkStage == 1 && Time.time >= startTime + 0.4f)
        {
            dialogSource.Play();
            talkStage++;
        } else if(talkStage == 2 && Time.time >= endTime)
        {
            dialogTextAnim.SetTrigger("StopTalk");
            talkStage++;
        } else if(talkStage == 3 && Time.time >= endTime + 0.6f)
        {
            dialogObject.SetActive(false);
            talkStage++;
        } else if(talkStage == 4 && Time.time >= endTime + 1.5f)
        {
            talkStage = 0;
            switch(currentId)
            {
                case 0:
                    DialogLine(1);
                    break;
                case 1:
                    DialogLine(2);
                    break;
                case 2:
                    DialogLine(3);
                    break;
                case 3:
                    am.movementEnabled = true;
                    break;
            }
        }
    }
    public void DialogLine(int id)
    {
        currentId = id;
        dialogObject.SetActive(true);
        dialogTextAnim.SetTrigger("Talk");
        switch(id)
        {
            case 0:
                am.movementEnabled = false;
                dialogText.text = "Greetings, and welcome to this esteemed gallery.";
                soundId = 0;
                break;
            case 1:
                DateTime currentTime = DateTime.Now;
                int currentHour = currentTime.Hour;
                string hourName;
                if(currentHour > 1 && currentHour < 5)
                {
                    hourName = "ungodly hour's";
                    soundId = 1;
                } else if(currentHour > 4 && currentHour < 12)
                {
                    hourName = "morning's";
                    soundId = 2;
                } else if(currentHour > 11 && currentHour < 20)
                {
                    hourName = "afternoon's";
                    soundId = 3;
                } else
                {
                    hourName = "evening's";
                    soundId = 4;
                }
                dialogText.text = "My name is Lawrence, and I will be your guide for this " + hourName + " tour.";
                break;
            case 2:
                dialogText.text = "The works in our current gallery were sourced by a mysterious individual whose name is not known.";
                soundId = 5;
                break;
            case 3:
                soundId = 6;
                dialogText.text = "If you are ready to begin our tour, please follow me to the right.";
                break;
            //art comments start here
            case 4:
                dialogText.text = "This piece is praised for its bold use of color.";
                break;
            case 5:
                dialogText.text = "One can tell that the artist of this piece did not play by the rules of art.";
                break;
            case 6:
                dialogText.text = "This piece was originally much larger, but was scaled down by our expert team for an easier viewing experience.";
                break;
            case 7:
                dialogText.text = "I find this piece rather small for my liking, but you may draw your own conclusions.";
                break;
            case 8:
                dialogText.text = "The origin of this piece is mysterious. I prefer to believe it was a gift from above.";
                break;
            case 9:
                dialogText.text = "Many struggle to see the deeper meaning of this piece, but experts agree: it symbolizes death in all its forms.";
                break;
            case 10:
                dialogText.text = "This piece was inspired by the beauty of love. How charming!";
                break;
            case 11:
                dialogText.text = "You can truly feel the agony of the artist expressed through this piece.";
                break;
            case 12:
                dialogText.text = "Upon this piece's original release, critics did not look upon it so fondly, but it has aged very well.";
                break;
            case 13:
                dialogText.text = "This is an abstract piece, experts cannot quite agree on what it means.";
                break;
            case 14:
                dialogText.text = "This is widely believed to be the artist's last piece before they passed away due to mental health struggles.";
                break;
            case 15:
                dialogText.text = "This is one of my least favorite pieces in the gallery. I find it very grotesque.";
                break;
            case 16:
                dialogText.text = "This is one of my very favorite pieces in the gallery. I adore its form and message.";
                break;
            case 17:
                dialogText.text = "This piece was rescued from the basement of a collector, where it had begun to rot.";
                break;
            case 18:
                dialogText.text = "This piece includes colors only visible by some insects!";
                break;
            case 19:
                dialogText.text = "This piece will occasionally emit a low rumbling sound from a speaker hidden inside.";
                break;
            case 20:
                dialogText.text = "Small mammals have an inexplicable hatred for this piece.";
                break;
            case 21:
                dialogText.text = "This piece is very boring. I feel myself drifting off just viewing it now...";
                break;
            case 22:
                dialogText.text = "This piece frightens me significantly. Let's quickly move on.";
                break;
            case 23:
                dialogText.text = "This is one of the oldest pieces currently on display.";
                break;
            case 24:
                dialogText.text = "This piece is a relatively new addition by an up-and-coming artist.";
                break;
            case 25:
                dialogText.text = "This piece is part of a much larger set of 27 works by the same artist.";
                break;
            case 26:
                dialogText.text = "I feel refreshed and energized whenever I see this piece.";
                break;
            case 27:
                dialogText.text = "This piece cost an astonishing 37 million pounds to produce. The vast majority of this money went into funding the bottom left corner.";
                break;
            case 28:
                dialogText.text = "This piece was an experiement in the affordability of art, and cost only a single Argentine peso to produce.";
                break;
            case 29:
                dialogText.text = "Es físicamente imposible describir esta obra en una lengua que no es el español.";
                break;
            case 30:
                dialogText.text = "This piece was done by the artist's pet cat.";
                break;
            case 31:
                dialogText.text = "Many guests report increased feelings of hunger after viewing this piece.";
                break;
            case 32:
                dialogText.text = "If you need to take a bathroom break, do it while I explain this piece.";
                break;
            case 33:
                dialogText.text = "If this piece were at any other gallery, it would need to be surrounded by armed guards to keep it safe.";
                break;
            case 34:
                dialogText.text = "This piece sold at auction for 67 million dollars.";
                break;
            case 35:
                dialogText.text = "This piece was stolen from its previous exhibition. Don't question how we acquired it.";
                break;
            case 36:
                dialogText.text = "Every character in this piece wears a profoundly depressed expression.";
                break;
            case 37:
                dialogText.text = "While this piece seems easy to replicate, it is the culmination of the artist's lifelong struggle to produce beauty.";
                break;
            case 38:
                dialogText.text = "Many an aspiring suitor has been inspired to propose to their love by this painting.";
                break;
            case 39:
                dialogText.text = "Critics describe this piece as \"average\".";
                break;
            case 40:
                dialogText.text = "The artist of this piece created it while on several psychoactive drugs.";
                break;
            case 41:
                dialogText.text = "This is a depiction of the last thing someone sees before they die.";
                break;
            case 42:
                dialogText.text = "This piece was created as a joke, and it remains one to this day.";
                break;
            case 43:
                dialogText.text = "This piece is a beautiful social commentary on many things.";
                break;
            case 44:
                dialogText.text = "This piece was actually painted with various kinds of canned soup!";
                break;
            case 45:
                dialogText.text = "This piece is normally imprisoned for murder, but it was let out for today.";
                break;
            case 46:
                dialogText.text = "At least 2 people have seen this painting.";
                break;
            case 47:
                dialogText.text = "Our staff ordered this piece from the shopping website Amazon.com.";
                break;
            case 48:
                dialogText.text = "If one looks very closely at this piece, it can be seen that it is actually a mosaic made of toenail clippings!";
                break;
            case 49:
                dialogText.text = "This piece was made by a 3D printer whose nozzle was damaged in a tragic boating accident.";
                break;
            case 50:
                dialogText.text = "This piece was created by AI. By this, I refer to famous painter Amazing Intelligentartist.";
                break;
            case 51:
                dialogText.text = "From behind, this piece is held together with duct tape.";
                break;
            case 52:
                dialogText.text = "This piece is even worse than that one banana.";
                break;
            case 53:
                dialogText.text = "Surprisingly, I created this piece. Do you like it?";
                break;
            case 54:
                dialogText.text = "This piece is painted on the backs of printed posts from the Facebook group \"Catholics Against Seedless Watermelons\".";
                break;
            case 55:
                dialogText.text = "This piece symbolizes the beauty of nature.";
                break;
            case 56:
                dialogText.text = "I've never seen this piece before. What is it doing here?";
                break;
            case 57:
                dialogText.text = "This piece has tried to escape the gallery several times during the night.";
                break;
            case 58:
                dialogText.text = "This piece was created by a child prodigy using a brush made of cooked spaghetti.";
                break;
            case 59:
                dialogText.text = "This piece is a spectrogram of a man passing gas.";
                break;
            case 60:
                dialogText.text = "This piece was created inside the Desmos graphing calculator.";
                break;
            case 61:
                dialogText.text = "This piece has been formally classified as a cognitohazard.";
                break;
            case 62:
                dialogText.text = "This piece was created using the map feature of the popular video game Minecraft.";
                break;
            case 63:
                dialogText.text = "This piece was created in the frozen wastelands of Antarctica, with the help of some nearby penguins.";
                break;
            case 64:
                dialogText.text = "After seeing this piece, many viewers have one question: Why are my eyes bleeding?";
                break;
            case 65:
                dialogText.text = "If you look at this piece for too long, the armed gunmen hidden in the rafters will shoot you down.";
                break;
            case 66:
                dialogText.text = "Although it looks very much like food, please refrain from consuming this piece.";
                break;
            case 67:
                dialogText.text = "Please put on the provided complementary sunglasses while viewing this piece.";
                break;
            case 68:
                dialogText.text = "While viewing this piece, please remove your shoes and belt, and place all large electronics in the nearby bin.";
                break;
            case 69:
                dialogText.text = "This piece is an extremely impressive feat of engineering.";
                break;
            case 70:
                dialogText.text = "This piece defies all human wisdom and understanding.";
                break;
            case 71:
                dialogText.text = "After our tour, you may purchase this piece in mug or t-shirt form in our gift shop.";
                break;
            case 72:
                dialogText.text = "I wish I had never seen this painting, but now I'm stuck here telling you all about it.";
                break;
            case 73:
                dialogText.text = "This piece is objectively ugly beyond all measure.";
                break;
            case 74:
                dialogText.text = "We offer our apologies as this piece has not been cleaned in several years.";
                break;
            case 75:
                dialogText.text = "I am contractually obligated to say I like this piece.";
                break;
        }
        //eventually add sound length here
        if(id < 4)
        {
            dialogSource.clip = introLines[soundId];
            endTime = Time.time + dialogLines[soundId].length + 0.3f;
        } else
        {
            soundId = id - 4;
            dialogSource.clip = dialogLines[soundId];
            endTime = Time.time + dialogLines[soundId].length + 0.3f;
        }
        talkStage = 1;
        startTime = Time.time;
    }
}
