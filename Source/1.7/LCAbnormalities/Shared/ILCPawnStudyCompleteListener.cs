using System.Collections.Generic;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>允许通过静态路由器接收任意异想体研究完成事件的状态接口。</summary>
    public interface ILCPawnStudyCompleteListener
    {
        void OnStudyCompleted(Pawn studier, CompAbnormality abnormality, LC_StudyResult result);
    }
}
