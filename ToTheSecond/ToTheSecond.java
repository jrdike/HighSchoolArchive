import java.io.*;
import java.awt.*;
import java.awt.event.*;
import javax.swing.*;
import java.util.*;
//Make sure stdlib.jar is included in classpath
public class ToTheSecond{
   static File f = new File("X.txt");
   public static void main(String[]args) throws Exception{
      int score = 0;
      boolean alive = true;
      KeyboardInput keyboard = new KeyboardInput();
      String difficulty = "N";
      long xTime = 500;
      int x = (int)(Math.random()*90)+10;
      Decoder encoder = new Decoder(x, f);
      
      //Makes initial frame
      Frame gui = new Frame();
      gui.addKeyListener(keyboard);
      gui.setSize(500,500);
      gui.setVisible(true);
      Label difficultyHeader = new Label("Choose Your Difficulty");
      difficultyHeader.setBounds(new Rectangle(25,25,400,25));
      Label normal = new Label("Up Arrow: Normal");
      normal.setBounds(new Rectangle(25,125,400,25));
      Label hard = new Label("Right Arrow: Hard");
      hard.setBounds(new Rectangle(25,225,400,25));
      Label veryHard = new Label("Down Arrow: Very Hard");
      veryHard.setBounds(new Rectangle(25,325,400,25));
      Label insane = new Label("Left Arrow: Insane");
      insane.setBounds(new Rectangle(25,425,400,25));
      Label weirdBug = new Label("");
      weirdBug.setBounds(new Rectangle(25,475,400,24));
      gui.add(difficultyHeader);
      gui.add(normal);
      gui.add(hard);
      gui.add(veryHard);
      gui.add(insane);
      gui.add(weirdBug);
      //waits for input
      boolean notOther = true;
      String choice = "";
      while(notOther){
         checkForInput(keyboard);
         choice = keyboard.getLatestInput();
         if(!(choice.equals("Other"))){
            notOther = false;
         }
      }
      if(choice.equals("Right")){
         difficulty="H";
         xTime = 500;
      }else if(choice.equals("Down")){
         difficulty="V";
         xTime = 450;
      }else if(choice.equals("Left")){
         difficulty="I";
         xTime = 400;   
      }else{
         difficulty="N";
         xTime = 600;
      } 
      //clears frame
      gui.remove(difficultyHeader);
      gui.remove(normal);
      gui.remove(hard);
      gui.remove(veryHard);
      gui.remove(insane);
      gui.remove(weirdBug);
      gui.setVisible(false);
      
      //Running Game
      ArrayList<Obstacle>gameObstacles = new ArrayList<Obstacle>();
      StdDraw.setCanvasSize(600,600);
      StdDraw.enableDoubleBuffering();
      StdDraw.setPenColor();
      StdDraw.setPenRadius();
      StdDraw.setScale(0,600);
      StdDraw.filledSquare(300,300,25);
      StdDraw.setPenColor(Color.BLACK);
      StdDraw.filledCircle(300,350,10);
      int ballSide = 3;
      StdDraw.show();
      long startTime = System.currentTimeMillis();
      long obstacleTime = startTime;
      while(alive){
         score = (int)((System.currentTimeMillis() - startTime)/1000);
         String i = getInput();
         if(i.equals("Up")){
            clearCircles();
            StdDraw.setPenColor(Color.BLACK);
            StdDraw.filledCircle(300,350,10); 
            StdDraw.show();  
            ballSide = 3;
         }else if(i.equals("Down")){
            clearCircles();
            StdDraw.setPenColor(Color.BLACK);
            StdDraw.filledCircle(300,250,10); 
            StdDraw.show();
            ballSide = 2;        
         }else if(i.equals("Left")){
            clearCircles();
            StdDraw.setPenColor(Color.BLACK);
            StdDraw.filledCircle(250,300,10); 
            StdDraw.show();  
            ballSide = 1;  
         }else if(i.equals("Right")){
            clearCircles();
            StdDraw.setPenColor(Color.BLACK);
            StdDraw.filledCircle(350,300,10);
            StdDraw.show(); 
            ballSide = 4;  
         }else{ /*Do Nothing*/ }
         long iTime = System.currentTimeMillis() - obstacleTime;
         if(iTime >= xTime){
            obstacleTime = System.currentTimeMillis();
            Obstacle o = new Obstacle(difficulty);
            gameObstacles.add(o);
         }
         for(int j=0; j<gameObstacles.size(); j++){
            drawSides(600-gameObstacles.get(j).getSize(), gameObstacles.get(j).getSize(), true, gameObstacles.get(j).getSide());
            boolean b1 = gameObstacles.get(j).checkClearance(ballSide);
            if(!b1){
               alive = false;
            }
            gameObstacles.get(j).downSize(); 
            if(gameObstacles.get(j).getSize() < 330){
               drawSides(600-gameObstacles.get(j).getSize(), gameObstacles.get(j).getSize(), true, gameObstacles.get(j).getSide());
               StdDraw.show();
               gameObstacles.remove(j);
               j--;
            }else{
               drawSides(600-gameObstacles.get(j).getSize(), gameObstacles.get(j).getSize(), false, gameObstacles.get(j).getSide());   
               StdDraw.show();
            }
         }
      }
      
      
      //Displays score
      StdDraw.clear();
      StdDraw.setCanvasSize(1,1);
      StdDraw.disableDoubleBuffering();
      String yourScore = "Your Score: "+score;
      int shift = encoder.DecodeShift(difficulty);
      Decoder d = new Decoder(shift, f);
      int hiScore = d.DecodeScore(difficulty);
      if(score > hiScore){
         encoder.Encode(difficulty, score);
         hiScore = score;
      }
      String highScore = "High Score: "+hiScore;
      
      gui = new Frame();
      gui.addKeyListener(keyboard);
      gui.setSize(500,500);
      gui.setVisible(true);
      Label ys = new Label(yourScore);
      ys.setBounds(new Rectangle(25,125,400,25));
      Label hs = new Label(highScore);
      hs.setBounds(new Rectangle(25,225,400,25));
      Label close = new Label("Press Something to Close the Game");
      close.setBounds(new Rectangle(25,425,400,25));
      weirdBug = new Label("");
      weirdBug.setBounds(new Rectangle(25,475,400,24)); 
      gui.add(ys);
      gui.add(hs);
      gui.add(close);
      gui.add(weirdBug);
      
      checkForInput(keyboard);
      System.exit(1);
      
      
   }
   public static void checkForInput(KeyboardInput keyboard){
      int a = keyboard.getNumInputs();
      int b = a;
      while(b==a){
         System.out.print("");
         b = keyboard.getNumInputs();
      }
   }
   
   public static String getInput(){
      if(StdDraw.isKeyPressed(KeyEvent.VK_UP)){
         return "Up";
      }else if(StdDraw.isKeyPressed(KeyEvent.VK_DOWN)){
         return "Down";
      }else if(StdDraw.isKeyPressed(KeyEvent.VK_LEFT)){
         return "Left";
      }else if(StdDraw.isKeyPressed(KeyEvent.VK_RIGHT)){
         return "Right";
      }else{
         return "No";
      }
   }
   
   public static void clearCircles(){
      StdDraw.setPenColor(Color.WHITE);
      StdDraw.filledCircle(300,350,10);
      StdDraw.filledCircle(300,250,10);
      StdDraw.filledCircle(350,300,10);
      StdDraw.filledCircle(250,300,10);
   }
   
   public static void drawSides(double x, double y, boolean white, int side){
      StdDraw.setPenRadius(0.02);
      if(white){
         StdDraw.setPenColor(Color.WHITE);
         StdDraw.setPenRadius(0.022);
      }else{
         StdDraw.setPenColor(Color.BLACK);
      }
      if(side!=1){
         StdDraw.line(x,x,x,y);
         StdDraw.show();
      } 
      if(side!=2){
         StdDraw.line(x,x,y,x);
         StdDraw.show();
      }
      if(side!=3){
         StdDraw.line(x,y,y,y);
         StdDraw.show();
      }
      if(side!=4){
         StdDraw.line(y,x,y,y);
         StdDraw.show();
      } 
      StdDraw.setPenColor(Color.BLACK);
   }
}