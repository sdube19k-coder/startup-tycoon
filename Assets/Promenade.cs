using UnityEngine;
using static UnityEngine.Mathf;
public partial class Town {
 const float North=748,South=1379,West=1036,East=1197;
 static readonly Vector2 Square=new(1420,1434);
 void VisitSquare(){Open(-1);goal=Square;}
 Vector2 Navigate(float amount){
  if(s.Inside){
   goal.x=Clamp(goal.x,198,510);goal.y=Clamp(goal.y,400,972);
   return Vector2.MoveTowards(Pos,goal,amount);
  }
  goal.x=Clamp(goal.x,285,2010);goal.y=Clamp(goal.y,517,1547);
  bool onBridge=Pos.y>North&&Pos.y<South;
  bool crossing=goal.y>North&&goal.y<South;
  if(crossing&&!manual){
   if(goal.x<West||goal.x>East)goal.y=goal.y<(North+South)/2?North:South;
   else goal.x=Clamp(goal.x,West,East);
  }
  Vector2 target=goal;
  if(!manual){
   if(Pos.y<=North&&goal.y>North)target=new(Clamp(goal.x,West,East),Min(goal.y,South));
   if(Pos.y>=South&&goal.y<South)target=new(Clamp(goal.x,West,East),Max(goal.y,North));
   if(onBridge)target=new(Clamp(goal.x,West,East),Clamp(goal.y,North,South));
   if((target.x!=goal.x||target.y!=goal.y)&&!onBridge&&(Pos.x<West||Pos.x>East))
    target=new(Clamp(Pos.x,West,East),Pos.y<=North?North:South);
   if(!onBridge&&crossing&&goal.y>North&&goal.y<South&&(Pos.x<West||Pos.x>East))
    target=new(Clamp(Pos.x,West,East),Pos.y<=North?North:South);
  }
  var next=Vector2.MoveTowards(Pos,target,amount);
  if(next.y>North&&next.y<South){
   if(onBridge)next.x=Clamp(next.x,West,East);
   else if(next.x<West||next.x>East)next.y=Pos.y<=North?North:South;
  }
  return next;
 }
}
