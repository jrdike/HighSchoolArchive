import java.awt.*;
public class Obstacle{
   private int side;
   private double size;
   private double speed;
   public Obstacle(String difficulty){
      if(difficulty.equals("N")){
         speed = 5;
      }else if(difficulty.equals("H")){
         speed = 6;
      }else if(difficulty.equals("V")){
         speed = 7;
      }else if(difficulty.equals("I")){
         speed = 8;
      }else{
         speed = 5;
      }
      size = 600;
      side = (int)(Math.random()*4 + 1); 
   }
   public boolean checkClearance(int ballSide){
      if(size <= 350 && size >= 340){
         if(side==ballSide){
            return true;
         }else{
            return false;
         }
      }
      return true;
   }
   public int getSide(){
      return side;
   }
   public double getSize(){
      return size;
   }
   public void downSize(){
      size = size - speed;
   }
   public String toString(){
      return "Obstacle of size "+size;
   }
}