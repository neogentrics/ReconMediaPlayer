#!/usr/bin/env bash
# Makes the invented album and film shown in the README's screenshots: drawn art, plain tones
# and made-up words, so nothing in the pictures belongs to anyone else.
# Needs ffmpeg and ImageMagick.  bash scripts/make-screenshot-media.sh <empty folder>
set -euo pipefail
out=${1:?give a folder to put the files in}
music="$out/Harbour Lights"
mkdir -p "$music"
font=$(fc-match -f '%{file}' 'sans:bold')

# The cover: a lighthouse at dusk.
convert -size 900x900 gradient:'#1b1f4b-#e8825a' \
  -fill '#f6d58e' -draw 'circle 640,300 640,390' \
  -fill '#2a2350' -draw 'rectangle 0,640 900,900' \
  -fill '#171233' -draw 'ellipse 230,660 260,70 180,360' \
  -fill '#f4efe6' -draw 'polygon 190,610 270,610 252,340 208,340' \
  -fill '#b9364a' -draw 'polygon 196,520 264,520 260,455 200,455' \
  -fill '#171233' -draw 'rectangle 200,305 260,342' \
  -fill '#ffe9a8' -draw 'rectangle 214,312 246,336' \
  -stroke '#f6d58e' -strokewidth 6 -draw 'line 330,720 520,720 line 560,760 800,760 line 300,800 420,800' \
  -stroke none -font "$font" -fill '#f4efe6' -gravity north -pointsize 76 -annotate +0+50 'HARBOUR LIGHTS' \
  -gravity south -pointsize 38 -annotate +0+34 'Marlow & the Tide Clocks' \
  "$out/cover.png"

track=0
for song in 'First Ferry:212' 'Salt on the Window:187' 'Kite Weather:164' 'The Long Pier:241' 'Home by Lamplight:198'; do
  track=$((track + 1))
  title=${song%:*}
  ffmpeg -hide_banner -loglevel error -y -f lavfi -i "sine=frequency=$((200 + track * 40)):duration=${song##*:}" \
    -i "$out/cover.png" -map 0 -map 1 -c:a libmp3lame -q:a 7 -c:v mjpeg -disposition:v attached_pic \
    -metadata title="$title" -metadata artist='Marlow & the Tide Clocks' -metadata album='Harbour Lights' \
    -metadata track="$track" -id3v2_version 3 "$music/0$track $title.mp3"
done

# The film: a night crossing, with a little boat that moves.
convert -size 1280x720 gradient:'#0d1236-#3d4f8a' \
  -fill '#f3ead0' -draw 'circle 980,160 980,228' \
  -fill '#ffffff' -draw 'circle 110,90 110,93 circle 300,170 300,172 circle 470,70 470,73 circle 690,210 690,212 circle 820,60 820,62 circle 1180,300 1180,303' \
  -fill '#141a3f' -draw 'rectangle 0,470 1280,720' \
  -fill '#0a0e26' -draw 'ellipse 180,480 330,60 180,360' \
  -fill '#e9e4da' -draw 'polygon 150,425 214,425 200,220 164,220' \
  -fill '#ffe9a8' -draw 'rectangle 166,192 198,222' \
  -stroke '#8fa0d8' -strokewidth 4 -draw 'line 900,500 1060,500 line 940,540 1020,540 line 520,610 640,610 line 760,680 900,680 line 120,590 220,590' \
  "$out/sea.png"
convert -size 220x170 xc:none \
  -fill '#7a3b2e' -draw 'polygon 10,115 210,115 175,160 45,160' \
  -fill '#f4efe6' -draw 'polygon 112,8 112,105 190,105' \
  -fill '#e8825a' -draw 'polygon 102,28 102,105 42,105' \
  "$out/boat.png"
ffmpeg -hide_banner -loglevel error -y -loop 1 -framerate 25 -i "$out/sea.png" -loop 1 -framerate 25 -i "$out/boat.png" \
  -f lavfi -i 'sine=frequency=220' \
  -filter_complex "overlay=x='520+6*t':y='400+4*sin(t*2)',format=yuv420p" \
  -t 90 -c:v libx264 -c:a aac "$out/The Night Crossing.mp4"
cat > "$out/The Night Crossing.srt" <<'END'
1
00:00:00,000 --> 00:00:30,000
We should reach the lighthouse before the tide turns.

2
00:00:30,000 --> 00:01:30,000
Then row, and stop admiring the moon.
END
rm "$out/sea.png" "$out/boat.png" "$out/cover.png"
echo "Made in $out"
