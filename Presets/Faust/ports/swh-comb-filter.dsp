declare name "SWH Comb Filter";
declare author "Steve Harris";
declare license "GPL";

import("stdfaust.lib");

COMB_SIZE = 16384;

freq = hslider("[0] Band separation [unit:Hz]", 172.0, 16.0, 640.0, 0.1) : si.smoo;
fb   = hslider("[1] Feedback", 0.0, -0.99, 0.99, 0.001) : si.smoo;

offset = max(1.0, min(float(COMB_SIZE - 1), ma.SR / max(1e-3, freq)));

swh_comb_1190(d, feedback, x) = (x + interp) * 0.5
with {
    interp = de.fdelay3(COMB_SIZE, max(0.0, d - 1.0)) ~ (*(feedback) : +(x'));
};

process = swh_comb_1190(offset, fb);
