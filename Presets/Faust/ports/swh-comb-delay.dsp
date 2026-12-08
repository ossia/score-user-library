declare name "SWH Comb Delay";
declare author "Based on James McCartney (SuperCollider) & Andy Wingo (swh-plugins)";
declare license "GPL";

import("stdfaust.lib");

MAX_DELAY = 524288;
LOG001    = -6.9077552789;

calc_feedback(delaytime, decaytime) =
    ba.if((delaytime == 0.0) | (decaytime == 0.0),
          0.0,
          ma.signum(decaytime) * exp(LOG001 * delaytime / max(1e-9, abs(decaytime))));

calc_delay(delaytime) = max(1.0, min(float(MAX_DELAY), delaytime * ma.SR));

sc_comb_core(delay_fn, delaytime, decaytime, x) =
    (delay_fn(MAX_DELAY, max(0.0, del - 1.0)) ~ (*(fb) : +(x')))
with {
    del = calc_delay(delaytime);
    fb  = calc_feedback(delaytime, decaytime);
};

comb_n(delaytime, decaytime) = sc_comb_core(\(maxd, d).(de.delay(maxd, int(d))), delaytime, decaytime);
comb_l(delaytime, decaytime) = sc_comb_core(de.fdelay, delaytime, decaytime);
comb_c(delaytime, decaytime) = sc_comb_core(de.fdelay3, delaytime, decaytime);

max_delay  = hslider("[0] Max Delay (unused) [unit:s]", 1.0, 0.0, 10.0, 0.01);
delay_time = hslider("[1] Delay Time [unit:s]", 0.05, 0.0, 10.0, 0.0001) : si.smoo;
decay_time = hslider("[2] Decay Time (RT60) [unit:s]", 1.0, -10.0, 10.0, 0.001) : si.smoo;
interp_sel = nentry("[3] Interpolation [style:menu{'Non-interpolating (comb_n)':0;'Linear (comb_l)':1;'Cubic (comb_c)':2}]", 1, 0, 2, 1);

process = _ <: comb_n(delay_time, decay_time),
               comb_l(delay_time, decay_time),
               comb_c(delay_time, decay_time)
            : ba.selectn(3, int(interp_sel));
