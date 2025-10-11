# CharKole Gravity

## Overview
The CharKole Gravity Unity package implements custom gravity.
By using the custom gravity sources, rigidbodies can be accelerated towards spheres, planes, or cubes instead of just planes.

## Package Contents
- GravitySystem.cs
  - Singleton for managing GravitySources and calculating gravity.
- GravityRigidbody.cs
  - Class for applying gravity to rigidbodies.
- BaseGravitySource.cs
  - Abstract class for implementing custom gravity sources.
- GravitySourcePlane.cs
  - BaseGravitySource child class for applying flat/planar gravity.
- GravitySourceCube.cs
  - BaseGravitySource child class for applying gravity around a box.
- GravitySourceSphere.cs
  - BaseGravitySource child class for applying spherical gravity.

## Usage
- Create object and apply GravitySourcePlane / GravitySourceCube / GravitySourceSphere to it.
- Create object and apply GravityRigidbody to it.
- GravitySystem registers all active gravity sources, but defaults to Physics.gravity if no sources are in a scene.
