// Spooky action at a distance
// Wokwi slider -> Python bridge -> WebSocket -> this sketch
// 40 pairs of particles. Each left particle has a twin on the right that
// is never moved directly: it is always the mirror of its partner.

let socket;
let connected = false;
let raw = 32768;    // latest value from the bridge (0 to 65535)
let s = 0.5;        // smoothed value, 0 to 1
let prev = 0.5;     // last frame's value, to spot sudden jumps
let flash = 0;      // 100 when a "measurement" happens, then fades out
let pairs = [];
const NUM_PAIRS = 40;

function setup() {
  createCanvas(windowWidth, windowHeight);
  colorMode(HSB, 360, 100, 100, 100);

  let maxR = max(60, min(width / 4, height / 2) - 20);
  for (let i = 0; i < NUM_PAIRS; i++) {
    pairs.push({
      angle: random(TWO_PI),
      radius: random(30, maxR),
      offset: random(1000)
    });
  }

  connect();
}

// Connect to the Python bridge. If it isn't running yet, try again
// every 2 seconds, so it doesn't matter what order things are started in.
function connect() {
  socket = new WebSocket("ws://localhost:8765");
  socket.onopen = () => {
    connected = true;
    console.log("Connected to Python bridge");
  };
  socket.onclose = () => {
    connected = false;
    setTimeout(connect, 2000);
  };
  socket.onmessage = (event) => {
    raw = Number(event.data);
  };
}

function draw() {
  // Input: the Wokwi slider, or the mouse if the bridge isn't running
  let target = connected ? raw / 65535 : mouseX / width;
  target = constrain(target, 0, 1);
  s = lerp(s, target, 0.1); // smooth it out

  // Spooky bit: a sudden jump on the slider counts as a "measurement"
  if (abs(target - prev) > 0.05 && flash < 20) {
    measure();
  }
  prev = target;

  // 4 of the mechanisms, each on a different mapping (the 5th is the flash above)
  let size = map(s, 0, 1, 4, 28);                              // 1. size: linear
  let hue = lerp(200, 340, s * s);                             // 2. colour: squared
  let speed = sqrt(s) * 0.05;                                  // 3. speed: square root
  let threads = constrain(map(s, 0.4, 0.7, 0, 60), 0, 60);     // 4. threads: threshold

  // Trails: low values leave long trails, high values short ones
  background(240, 60, 8, map(s, 0, 1, 15, 45));

  // The line between the two "far apart" halves
  stroke(0, 0, 100, 10);
  strokeWeight(1);
  line(width / 2, 0, width / 2, height);

  let cx = width / 4;
  let cy = height / 2;

  for (let p of pairs) {
    p.angle += speed;
    let wobble = (noise(p.offset + frameCount * 0.01) - 0.5) * 60 * s;
    let r = p.radius + wobble;

    let x = cx + cos(p.angle) * r;
    let y = cy + sin(p.angle) * r;
    let twinX = width - x; // the twin is just the mirror

    if (threads > 0) {
      stroke(hue, 60, 100, threads);
      line(x, y, twinX, y);
    }

    noStroke();
    let sat = map(flash, 0, 100, 80, 0); // flash turns both twins white
    fill(hue, sat, 100, 90);
    circle(x, y, size);
    circle(twinX, y, size);
  }

  flash = max(0, flash - 4);

  // Status text
  noStroke();
  fill(240, 60, 8);
  rect(0, height - 30, 200, 30); // clear the text area so numbers don't smear
  fill(0, 0, 100, 60);
  textSize(12);
  text(connected ? "Wokwi: " + raw : "No bridge: using mouse", 12, height - 12);
}

// Every pair jumps to a new random position at once.
// Only the left particle is changed; the twin follows instantly.
function measure() {
  flash = 100;
  for (let p of pairs) {
    p.angle = random(TWO_PI);
  }
}

function windowResized() {
  resizeCanvas(windowWidth, windowHeight);
}

