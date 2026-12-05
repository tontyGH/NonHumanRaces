local _proxyClass = LuaUserData.CreateStatic("LuaExtension.Extension+ExtensionProxy")

local NHR = {}

function NHR.RegisterSpecies(identifier, settings)
    _proxyClass.RegisterSpecies(Identifier(identifier), settings or {})
end

return NHR