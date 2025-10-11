# Changelog

## [0.1.0] - 2025-10-11

### Added
- GravitySystem: Singleton for managing GravitySources and calculating gravity.
- GravityRigidbody: class for applying gravity to rigidbodies.
- BaseGravitySource: abstract class for implementing custom gravity sources.
- GravitySourcePlane: BaseGravitySource child class for applying flat/planar gravity.
- GravitySourceCube: BaseGravitySource child class for applying gravity around a box.
- GravitySourceSphere: BaseGravitySource child class for applying spherical gravity.