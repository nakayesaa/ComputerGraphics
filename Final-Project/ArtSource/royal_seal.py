from pathlib import Path
from math import pi, sin, cos, sqrt, atan2, exp, hypot
import bpy

out = Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)

# Grain and fine tool marks made for the seal's oak backing and defendant dock.
size = 512
grain = bpy.data.images.new("Court oak hand-authored grain",size,size,alpha=False)
pixels=[]
for y in range(size):
    v=y/size
    for x in range(size):
        u=x/size
        phase=2*pi*(u*15+.34*sin(v*2*pi)+.24*sin(v*6*pi+u*4*pi)+.12*sin(v*16*pi))
        broad=.5+.5*sin(phase)
        ring=.5+.5*sin(phase*2)
        rasp=.5+.5*sin(2*pi*(u*127+v*2))
        knot=exp(-((u-.61)**2/0.007+(v-.52)**2/0.027))
        value=.56+.12*broad+.07*ring+.055*rasp-.16*knot
        pixels.extend((.25+value*.34,.098+value*.25,.039+value*.139,1))
grain.pixels.foreach_set(pixels)
grain.filepath_raw=str(out/'CourtOak.png')
grain.file_format='PNG'
grain.save()
grain.pack()

def material(name, rgb, metallic, rough):
    m=bpy.data.materials.new(name)
    m.diffuse_color=(*rgb,1)
    m.use_nodes=True
    shader=m.node_tree.nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value=(*rgb,1)
    shader.inputs['Metallic'].default_value=metallic
    shader.inputs['Roughness'].default_value=rough
    return m,shader
oak,sh=material('Court oak',(.29,.125,.046),0,.59)
tex=oak.node_tree.nodes.new('ShaderNodeTexImage')
tex.name='Custom court oak grain'
tex.image=grain
oak.node_tree.links.new(tex.outputs['Color'],sh.inputs['Base Color'])
iron,_=material('Dark forged iron',(.085,.086,.095),.45,.37)
brass,_=material('Hammered brass',(.52,.27,.077),.62,.32)
seal,_=material('Embossed brass',(.67,.39,.12),.57,.32)

def disc(name, radius, depth, location, mat, sides=64):
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=radius,depth=depth,location=location,rotation=(pi/2,0,0))
    mesh=bpy.context.object
    mesh.name=name
    mesh.data.materials.append(mat)
    bevel=mesh.modifiers.new('Softened metal edge','BEVEL')
    bevel.width=min(depth*.17,.025)
    bevel.segments=3
    mesh.modifiers.new('Weighted highlights','WEIGHTED_NORMAL')
    return mesh

disc('Oak Backing',1.10,.16,(0,.02,0),oak)
disc('Brass Rim',1.02,.105,(0,-.092,0),brass)
disc('Iron Field',.90,.08,(0,-.153,0),iron)
disc('Brass Inlay',.66,.022,(0,-.202,0),brass)
disc('Inner Field',.59,.035,(0,-.221,0),iron)
for i in range(12):
    theta=2*pi*i/12
    disc(f'Brass Stud {i+1:02d}',.041,.045,(.82*cos(theta),-.205,.82*sin(theta)),brass,16)

# Eight directions, alternating long and short rays. This crest is specific to this court.
shape=[]
for i in range(16):
    theta=pi/2+pi*i/8
    radius=([.51,.14,.36,.14][i%4])
    shape.append((radius*cos(theta),radius*sin(theta)))
points=[(x,depth,z) for depth in (-.245,-.294) for x,z in shape]
count=len(shape)
faces=[tuple(reversed(range(count))),tuple(range(count,count*2))]
faces.extend((i,(i+1)%count,(i+1)%count+count,i+count) for i in range(count))
mesh=bpy.data.meshes.new('Crest profile')
mesh.from_pydata(points,[],faces)
mesh.update()
obj=bpy.data.objects.new('Pulse Crest',mesh)
bpy.context.collection.objects.link(obj)
mesh.materials.append(seal)
bevel=obj.modifiers.new('Embossed edges','BEVEL')
bevel.width=.012
bevel.segments=3
obj.modifiers.new('Weighted highlights','WEIGHTED_NORMAL')

bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=str(out/'CourtSeal.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',
                         object_types={'MESH'},add_leaf_bones=False,bake_space_transform=True,path_mode='STRIP')
bpy.ops.wm.save_as_mainfile(filepath=str(out/'CourtSeal.blend'))
