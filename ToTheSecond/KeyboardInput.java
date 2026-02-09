import java.awt.event.*;
import java.util.*;
public class KeyboardInput implements KeyListener{
   private ArrayList<String>inputs;
   public KeyboardInput(){
      inputs = new ArrayList<String>();
   }
   public void keyPressed(KeyEvent e){
      if(e.getKeyCode() == KeyEvent.VK_UP){
         inputs.add("Up");
      }else if(e.getKeyCode() == KeyEvent.VK_LEFT){
         inputs.add("Left");
      }else if(e.getKeyCode() == KeyEvent.VK_RIGHT){
         inputs.add("Right");
      }else if(e.getKeyCode() == KeyEvent.VK_DOWN){
         inputs.add("Down");
      }else{
         inputs.add("Other");
      }
           
   }
   public String getLatestInput(){
      return inputs.get(inputs.size()-1);
   }
   public int getNumInputs(){
      return inputs.size();
   }
   
   public void keyTyped(KeyEvent e){}
   public void keyReleased(KeyEvent e){}
}