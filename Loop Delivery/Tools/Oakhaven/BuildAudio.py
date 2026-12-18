"""Build Oakhaven's game clips from the project's CC0 library. Run with Python, numpy and scipy.
Paths are relative to this script. The field recordings and the design sheet are never modified.
Only original generated effects and the four isolated signature hits are rendered here.
"""
from pathlib import Path
import shutil
import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfilt, resample_poly

PROJECT = Path(__file__).resolve().parents[2]
GUIDE = PROJECT.parent / 'astra_persistent'
SOURCE = GUIDE / 'Downloads/Audio'
OUT = PROJECT / 'Assets/_Game/Audio/Oakhaven'
RATE = 48000
random = np.random.default_rng(1956)

# Keep the original, uncompressed-by-us music and environmental recordings.
LIBRARY = {
    'Districts': ['loopcity_0.ogg', 'strange_factory_bpm100_0.ogg', 'ASimpleTrifle_0.ogg', 'quantum-stone.ogg'],
    'Places': ['birds-isaiah658_0.ogg','loop_water_02.ogg','sfx100v2_loop_water_01.ogg',
               'sfx100v2_loop_machine_01.ogg','sfx100v2_loop_machine_03.ogg','fire-1_0.ogg',
               'sfx100v2_air_01.ogg','ticking clock - tick1.wav','ticking clock - tick2.wav'],
    'Motion': ['footstep_concrete_001.ogg','footstep_concrete_002.ogg','footstep_concrete_004.ogg',
               'footstep_wood_001.ogg','footstep_wood_003.ogg','bicycle_spokes-1.ogg',
               'rotating_bicycle_bell-1.ogg','impactPlank_medium_001.ogg','sfx100v2_wood_hit_01.ogg'],
    'Actions': ['bookFlip1.ogg','bookFlip2.ogg','bookClose.ogg','bookPlace2.ogg','cloth2.ogg',
                'doorOpen_1.ogg','doorClose_2.ogg','sfx100v2_lock_open_01.ogg','bell_ding2.wav',
                'impactBell_heavy_001.ogg','impactMetal_heavy_001.ogg','impactTin_medium_002.ogg',
                'metalLatch.ogg','metalClick.ogg','creak2.ogg','singlewind2.wav','multiwind2.wav',
                'typewriter1.wav','pluck_001.ogg','switch_005.ogg','tick_001.ogg','tick_002.ogg',
                'toggle_001.ogg','glass_002.ogg','dropLeather.ogg'],
}

def time(seconds):
    return np.arange(round(seconds*RATE)) / RATE

def ramp(t, duration):
    return .5 - .5*np.cos(np.pi*np.clip(t / duration,0,1))

def noise(t, low, high):
    wave = sosfilt(butter(3,[low,high],btype='bandpass',fs=RATE,output='sos'),random.standard_normal(len(t)))
    return wave / np.std(wave)

def render(name, wave, peak=.75, fade=.012):
    wave = np.asarray(wave)
    edge = ramp(time(len(wave)/RATE),fade)
    wave = wave * ((edge * edge[::-1])[:,None] if wave.ndim == 2 else edge * edge[::-1])
    wave = wave * peak / np.max(np.abs(wave))
    path = OUT/'Foley'/f'{name}.wav'
    path.parent.mkdir(parents=True,exist_ok=True)
    wavfile.write(path,RATE,np.rint(wave*32767).astype('<i2'))
    print(f'{name:20s} {len(wave)/RATE:.3f}s  peak {20*np.log10(peak):.1f} dBFS  rms {10*np.log10(np.mean(wave**2)):.1f} dBFS')

def signatures():
    rate, master = wavfile.read(GUIDE/'References/Audio/signatures.wav')
    assert rate == 22050 and len(master)==46305
    # Cut at the silent gaps. The paper fold leads straight into the stamp, so fade its last 6 ms.
    for name,start,end,peak in [
            ('Valve',.064,.338,.72), ('Maps',.521,1.036,.72),
            ('Wheel',1.036,1.354,.72), ('Bearings',1.418,2.035,.74)]:
        hit = master[round(start*rate):round(end*rate)].astype(float)
        render(name,resample_poly(hit,320,147),peak,.003 if name=='Wheel' else .006)

def chime(name, voices, length, peak):
    """Detuned tine pairs, soft felt transient and progressively damped overtones."""
    t=time(length)
    music=np.zeros((len(t),2))
    for note,delay,level,pan in voices:
        x=np.maximum(t-delay,0)
        env=ramp(x,.011)
        f=440*2**((note-69)/12)
        decay=1.5*(330/f)**.28
        tone=np.zeros(len(t))
        for ratio,amplitude,life in [(1,.78,decay),(1.0018,.22,decay*.86),(2.002,.17,.74),
                                      (3.009,.095,.37),(4.05,.047,.18),(6.16,.045,.089)]:
            tone+=amplitude*np.sin(2*np.pi*f*ratio*x)*np.exp(-x/life)
        tone+=.08*np.exp(-x/.016)*noise(t,620,4500)
        music+=level*(tone*env)[:,None]*np.sqrt([(1-pan)/2,(1+pan)/2])
    # Small early reflections live in the room, not on the entire game mix.
    dry=music.copy()
    for seconds,gain in [(.033,.13),(.057,.105),(.081,.097),(.133,.065),(.221,.04)]:
        i=int(seconds*RATE)
        music[i:]+=dry[:-i,::-1]*gain
    render(name,music,peak,.12)

def special_cues():
    # The midnight tick only hints at the major third. Save the full D6/9 voicing for Day Two.
    chime('FirstLight',[(62,.045,1,-.28),(69,.15,.78,.26),(78,.25,.30,.15)],2.3,.51)
    chime('DayTwo',[(50,0,.62,-.09),(57,.028,.60,.21),(62,.03,.77,-.32),
                    (66,.057,.69,.36),(69,.073,.48,-.17),(71,.116,.34,.25),(76,.24,.25,.38),(81,.48,.16,-.32)],4,.72)
    t=time(1.63)
    # A clock winding backwards through the fog, deliberately absent at the final tick.
    mist=np.zeros((len(t),2))
    for i,channel in enumerate(mist.T):
        air=noise(t,250,2150)*.20 + noise(t,85,530)*.30
        whoosh=np.exp(-((t-.815)/.39)**2)
        channel[:]=air*whoosh + .32*np.sin(2*np.pi*(380*t-96*t*t))*whoosh
        for n,start in enumerate([.045,.254,.413,.542,.653,.744,.817]):
            x=np.maximum(0,t-start)
            ring=np.sin(2*np.pi*(720+90*n+8*i)*x)
            channel[:]+=ramp(x,.001)*np.exp(-x/.022)*(ring+.6*air)
    render('Rewind',mist,.73,.11)
    # A seamless, quiet series of polyurethane wheel contacts on stone.
    t=time(2.4)
    rumble=(.36*noise(t,74,190)+.16*noise(t,275,670))*(1+.14*np.sin(2*np.pi*t*10))
    for start in [.02,.10,.55,.63,1.04,1.12,1.69,1.77,2.09,2.17]:
        x=np.maximum(t-start,0)
        rumble+=ramp(x,.002)*np.exp(-x/.014)*(1.36*np.sin(2*np.pi*244*x)+.3*noise(t,890,2200))
    render('Urethane',rumble,.64,.012)
    t=time(4.0)
    air=noise(t,100,540)*.66+noise(t,530,1950)*.09
    air*=.75+.17*np.sin(np.pi*t)+.06*np.cos(1.5*np.pi*t)
    render('HillBreeze',air,.58,.075)
    # Three distinct micro-actions used during Old Town's exchange.
    for name,base,starts in [('SeedPacket',4800,[.01,.028,.045,.11,.14,.16,.173,.19,.24,.265]),
                             ('PaintTins',580,[.01,.09,.26]),('ToolCase',820,[.017,.082,.14,.174,.322])]:
        t=time(.52)
        wave=np.zeros(len(t))
        for delay in starts:
            x=np.maximum(t-delay,0)
            pitch=base*random.uniform(.75,1.25)
            hiss=noise(t,base*.42,base*1.9)
            ring=np.sin(2*np.pi*pitch*x)+.45*np.sin(2*np.pi*pitch*2.7*x)
            wave+=ramp(x,.001)*np.exp(-x/(.007 if base>2000 else .055))*(ring*.65+hiss*.36)
        render(name,wave,.63)

def barge_horn():
    """Twin brass pipes echoing from the quay after the first bridge bell."""
    t = time(2.28)
    wave = np.zeros((len(t), 2))
    for pitch, delay, strength, pan in [(146.83, .39, 1, -.28), (184.98, .44, .64, .19)]:
        x = np.maximum(0, t-delay)
        pressure = ramp(x,.102) * (1-ramp(x-.89,.17))
        phase = 2*np.pi*pitch*(x-.0049*(1-np.exp(-19*x))-.00015*np.sin(2*np.pi*3.1*x))
        tone = sum(gain*np.sin(harmonic*phase) for harmonic,gain in enumerate(
            [0,1,.62,.48,.19,.16,.12,.07,.035,.01]))
        wave += (tone*pressure*strength)[:,None]*np.sqrt([(1-pan)/2,(1+pan)/2])
    dry = wave.copy()
    for seconds,gain in [(.09,.23),(.16,.18),(.248,.11),(.37,.08),(.505,.05),(.65,.03),(.78,.016)]:
        samples = round(seconds*RATE)
        wave[samples:] += dry[:-samples,::-1]*gain
    render('BargeHorn',wave,.48,.04)

if __name__ == '__main__':
    for folder,names in LIBRARY.items():
        dest=OUT/folder
        dest.mkdir(exist_ok=True,parents=True)
        for name in names:
            original,=SOURCE.rglob(name)
            if not (dest/name).exists():
                shutil.copyfile(original,dest/name)
    signatures()
    special_cues()
    barge_horn()
