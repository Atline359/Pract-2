using System;

public static class NpcExtension
{
    public static double GetDistance(this Npc npc, double playerX, double playerY)
    {
        return Math.Sqrt(Math.Pow(npc.CurrentCoordinates.x - playerX, 2) 
                         + Math.Pow(npc.CurrentCoordinates.y - playerY, 2));
    }
}