# ModMod's Nursery: A Gamified Exploration of FM Synthesis Techniques

This repository holds the code for the Unity project of my game, ModMod's Nursery.

## Demo Screenshots
<table>
  <tr>
    <td>
          <img width="2055" height="1155" alt="first" src="GitAssets/first.png" />
    </td>
    <td>
          <img width="2047" height="1144" alt="second" src="GitAssets/second.png" />
    </td>
    <td>
          <img width="2050" height="1150" alt="third" src="GitAssets/third.png" />
    </td>
  </tr>
</table>

<ol>
  <li>The colored boxes represent synth units, and the black boxes represent the 3 synth parts (melody, harmony, bass respectively from left to right) of the BGM the player can start and stop using the button at the bottom right of the screen. Each part is generated in real time and are modifiable in real time.</li>
  <li>To modify a synth part, drag one of the synth units into the black box of your choice.</li>
  <li>A synth unit's parameters can be changed by clicking it and adjusting the parameters in the menu that appears. While the synth is attached to a synth part, the synth part will change to match. For now, the only modifiable parameter is the index of modulation of the synth.
    <ol type="a">
      <li>For context, each synth is composed of two oscillators, or sound wave generators. One of these oscillators, the modulator, is applied to the frequency of the other oscillator, the carrier. The index of modulation refers to the strength of the modulator (its amplitude relative to the amplitude of the carrier).</li>
    </ol>
  </li>
</ol>
