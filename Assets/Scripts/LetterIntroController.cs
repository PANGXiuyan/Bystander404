using UnityEngine;

/// <summary>Editable background letter displayed after Start and before the first briefing.</summary>
public class LetterIntroController : PaperLetterController
{
    [SerializeField, TextArea(6, 16)] private string introText =
        "你进入了一个网络空间。\n\n一条消息正在传播，评论与转发不断增加。\n\n你是一名旁观者。\n接下来，你会遇到不同的网络情境，并选择自己的回应。";
    protected override string Prefix => "";
    protected override string Body => introText;
    [SerializeField, TextArea(6, 16)] private string introEnglishText =
        "You have entered an online space.\n\nA post is spreading. Comments and reposts keep growing.\n\nYou are a bystander. As different online situations unfold, you will choose how to respond.";
    protected override string EnglishBody => introEnglishText;
}
