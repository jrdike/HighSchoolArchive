import java.io.*;
//This code will not be explained
public class Decoder{
   String[]letters = {"-", "?", ")", "*", "@", "~", "=", "|", "(", "&"};
   int shift;
   File f;
   public Decoder(int x, File fil){
      shift = x;
      f = fil;
   }
   public void Encode(String difficulty, int score) throws Exception{
      int sumscore = score * shift;
      String SSscore = ""+sumscore;
      String[]sumscoreDigits = SSscore.split("");
      
      String shiftS = ""+shift;
      String[]shiftDigits = shiftS.split("");
      String encoded = difficulty;
      
      for(String digit: shiftDigits){
         int index = Integer.parseInt(digit);
         encoded += letters[index];
      }
      encoded += ".";
      for(String digit: sumscoreDigits){
         int index = Integer.parseInt(digit);
         encoded += letters[9-index];
      }
      
      String[]lines = new String[4];
      int lineIndex = -1;
      BufferedReader reader = new BufferedReader(new FileReader(f));
      for(int i=0; i<4; i++){
         lines[i]=reader.readLine();
         if(lines[i].substring(0,1).equalsIgnoreCase(difficulty)){
            lineIndex = i;
         }
      }
      
      FileWriter writer = new FileWriter(f, false);
      for(int i=0; i<4; i++){
         if(i==lineIndex){
            writer.write(encoded+"\n");
         }else{
            writer.write(lines[i]+"\n");
         }
      } 
      writer.close();
   }
   
   public int DecodeShift(String difficulty) throws Exception{
      String[]lines = new String[4];
      int lineIndex = -1;
      BufferedReader reader = new BufferedReader(new FileReader(f));
      for(int i=0; i<4; i++){
         lines[i]=reader.readLine();
         if(lines[i].substring(0,1).equalsIgnoreCase(difficulty)){
            lineIndex = i;
         }
      }
      String decoded = lines[lineIndex].substring(1);
      int a = decoded.indexOf(".");
      String s = decoded.substring(0,a);
      return Decode(s, false);
   }
   
   public int DecodeScore(String difficulty) throws Exception{
      String[]lines = new String[4];
      int lineIndex = -1;
      BufferedReader reader = new BufferedReader(new FileReader(f));
      for(int i=0; i<4; i++){
         lines[i]=reader.readLine();
         if(lines[i].substring(0,1).equalsIgnoreCase(difficulty)){
            lineIndex = i;
         }
      }
      String decoded = lines[lineIndex].substring(1);
      int a = decoded.indexOf(".");
      String s = decoded.substring(a+1);
      return Decode(s, true);
   }
   
   public int Decode(String line, boolean useShift) throws Exception{
      String x = "";
      String[]tokens = line.split("");
      for(String token: tokens){
         for(int i=0; i<letters.length; i++){
            if(token.equals(letters[i])){
               if(useShift){
                  x = x+""+(9-i);
               }else{
                  x = x+""+i;
               }
            }
         }
      }
      int xi = Integer.parseInt(x);
      if(useShift){
         xi = xi / shift;
      }
      return xi;
   }
   
}