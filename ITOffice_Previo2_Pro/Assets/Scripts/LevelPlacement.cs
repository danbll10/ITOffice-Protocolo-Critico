using UnityEngine;
using System.Collections.Generic;
// Flood-fill of collision-free floor guarantees randomized pickups can be reached.
public static class LevelPlacement
{
    public static void Arrange() {
        Physics2D.SyncTransforms();
        var floor=new List<Vector2>();var visited=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();
        var start=new Vector2Int(0,-11);queue.Enqueue(start);visited.Add(start);
        Vector2Int[] steps={Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
        while(queue.Count>0) {
            var cell=queue.Dequeue();Vector2 at=new Vector2(cell.x*.5f,cell.y*.5f);
            floor.Add(at);
            foreach(var step in steps){var n=cell+step;if(n.x< -22||n.x>22||n.y< -12||n.y>10||visited.Contains(n))continue;
                visited.Add(n);Vector2 point=new Vector2(n.x*.5f,n.y*.5f);if(Free(point))queue.Enqueue(n);
            }
        }
        var used=new List<Vector2>();used.Add(new Vector2(0,-5.3f));
        foreach(var item in Object.FindObjectsOfType<CollectibleItem>()) item.transform.position=Choose(floor,used,false,false);
        // Gun always placed in the reachable starting area, but on a different spot each run.
        EquipmentPickup.Spawn(Choose(floor,used,false,true),0);
        for(int i=0;i<4;i++)EquipmentPickup.Spawn(Choose(floor,used,false,false),i%2+1);
        for(int kind=3;kind<=5;kind++)EquipmentPickup.Spawn(Choose(floor,used,false,false),kind);
        EquipmentPickup.Spawn(Choose(floor,used,false,false),5);
        foreach(var enemy in Object.FindObjectsOfType<MalwareEnemy>())enemy.transform.position=Choose(floor,used,true,false);
        Physics2D.SyncTransforms();
    }
    static bool Free(Vector2 at){
        foreach(var c in Physics2D.OverlapCircleAll(at,.6f)) {
            if(c.GetComponent<PlayerController>()!=null || c.GetComponent<MalwareEnemy>()!=null)continue;
            if(!c.isTrigger)return false;
        }return true;
    }
    static Vector2 Choose(List<Vector2> floor,List<Vector2> used,bool enemy,bool gun){
        var candidates=new List<Vector2>();
        foreach(var at in floor){
            if(enemy && (Vector2.Distance(at,new Vector2(0,-5.3f))<6 || at.y< -1))continue;
            if(gun && (at.y> -3.5f || Mathf.Abs(at.x)>3.5f))continue;
            if(FinalBoss.Instance!=null && Vector2.Distance(at,FinalBoss.Instance.transform.position)<2)continue;
            bool near=false;foreach(var u in used)if(Vector2.Distance(at,u)<1.35f){near=true;break;}if(near)continue;
            // Keep stations and terminal approaches clear.
            foreach(var c in Physics2D.OverlapCircleAll(at,.7f))if(c.GetComponent<MissionTerminal>()!=null || c.GetComponent<EducationalInteractable>()!=null || c.GetComponent<NPCDialogue>()!=null)near=true;
            if(!near)candidates.Add(at);
        }
        if(candidates.Count==0)throw new System.InvalidOperationException("No reachable spawn positions remain.");
        Vector2 chosen=candidates[Random.Range(0,candidates.Count)];used.Add(chosen);return chosen;
    }
}
