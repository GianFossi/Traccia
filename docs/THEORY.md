# Theory Notes

The current domain generates a tubesheet holes layout pattern from boundary
geometry:

- outer diameter
- edge clearance
- hole diameter
- pitch
- layout pattern, square or triangular

All geometry values are interpreted in millimetres at the boundary, but public
property and variable names do not carry unit suffixes. Units belong in UI
labels, documentation and transport contracts, not in identifier names.

The architectural pattern remains deliberately small:

- validate input at the boundary
- normalize raw values into explicit domain geometry
- generate hole centres inside the usable tubesheet radius
- compose pure functions with explicit intermediate contracts
- keep JSON, DXF, file I/O and logging outside the calculation pipeline
