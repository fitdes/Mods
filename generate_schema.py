"""
SQL Schema Generator from EF Core DbContext
Parses TestEngContext.cs and generates CREATE TABLE SQL statements
"""

import re
import sys
from pathlib import Path

def parse_entity_configuration(content):
    """Parse EF Core entity configurations from OnModelCreating method"""
    
    # Find the OnModelCreating method
    match = re.search(r'protected override void OnModelCreating\(ModelBuilder modelBuilder\)(.*?)^    }', 
                     content, re.DOTALL | re.MULTILINE)
    
    if not match:
        print("Could not find OnModelCreating method")
        return []
    
    method_content = match.group(1)
    
    # Extract entity configurations
    entities = []
    pattern = r'modelBuilder\.Entity<(\w+)>\(entity =>(.*?)^\s+\}\);'
    
    for match in re.finditer(pattern, method_content, re.DOTALL | re.MULTILINE):
        entity_name = match.group(1)
        config = match.group(2)
        entities.append((entity_name, config))
    
    return entities

def generate_sql_from_entity(entity_name, config):
    """Generate CREATE TABLE SQL from entity configuration"""
    
    # Extract table name
    table_match = re.search(r'\.ToTable\("(\w+)"\)', config)
    table_name = table_match.group(1) if table_match else entity_name
    
    # Extract properties
    columns = []
    primary_key = None
    foreign_keys = []
    
    # Find primary key
    pk_match = re.search(r'\.HasKey\(e => e\.(\w+)\)', config)
    if pk_match:
        primary_key = pk_match.group(1)
    
    # Find properties
    prop_pattern = r'entity\.Property\(e => e\.(\w+)\)(.*?)(?=entity\.|;)'
    for prop_match in re.finditer(prop_pattern, config, re.DOTALL):
        prop_name = prop_match.group(1)
        prop_config = prop_match.group(2)
        
        column_def = generate_column_definition(prop_name, prop_config)
        columns.append(column_def)
    
    # Find foreign keys
    fk_pattern = r'entity\.HasOne\(d => d\.(\w+)\).*?\.HasForeignKey\(d => d\.(\w+)\).*?\.HasConstraintName\("(\w+)"\)'
    for fk_match in re.finditer(fk_pattern, config, re.DOTALL):
        nav_prop = fk_match.group(1)
        fk_column = fk_match.group(2)
        constraint_name = fk_match.group(3)
        foreign_keys.append((fk_column, constraint_name))
    
    # Generate SQL
    sql = f"CREATE TABLE [{table_name}] (\n"
    sql += ",\n".join(f"    {col}" for col in columns)
    
    if primary_key:
        sql += f",\n    CONSTRAINT [PK_{table_name}] PRIMARY KEY CLUSTERED ([{primary_key}])"
    
    sql += "\n);\nGO\n\n"
    
    return sql, foreign_keys

def generate_column_definition(prop_name, prop_config):
    """Generate column definition from property configuration"""
    
    # Get column name
    col_match = re.search(r'\.HasColumnName\("(\w+)"\)', prop_config)
    col_name = col_match.group(1) if col_match else prop_name
    
    # Get data type
    type_match = re.search(r'\.HasColumnType\("(.*?)"\)', prop_config)
    if type_match:
        data_type = type_match.group(1)
    else:
        # Try HasMaxLength
        maxlen_match = re.search(r'\.HasMaxLength\((\d+)\)', prop_config)
        if maxlen_match:
            data_type = f"nvarchar({maxlen_match.group(1)})"
        else:
            data_type = "nvarchar(max)"  # Default
    
    # Check if required
    is_required = '.IsRequired()' in prop_config
    is_nullable = 'NOT' if is_required else ''
    
    # Check for default value
    default_match = re.search(r'\.HasDefaultValueSql\("(.*?)"\)', prop_config)
    default_clause = f" DEFAULT {default_match.group(1)}" if default_match else ""
    
    # Check for identity
    identity_clause = ""
    if 'ValueGeneratedOnAdd' in prop_config or prop_name.endswith('Id'):
        identity_clause = " IDENTITY(1,1)"
    
    return f"[{col_name}] {data_type}{identity_clause} {is_nullable}{default_clause}"

def main():
    # Read TestEngContext.cs
    context_file = Path(__file__).parent / "MODS" / "Utils" / "TestEngDb" / "TestEngContext.cs"
    
    if not context_file.exists():
        print(f"Error: Could not find {context_file}")
        return 1
    
    print("Reading TestEngContext.cs...")
    content = context_file.read_text(encoding='utf-8')
    
    print("Parsing entity configurations...")
    entities = parse_entity_configuration(content)
    
    if not entities:
        print("No entities found!")
        return 1
    
    print(f"Found {len(entities)} entities")
    
    # Generate SQL
    output_file = Path(__file__).parent / "CreateDatabase.sql"
    
    with open(output_file, 'w', encoding='utf-8') as f:
        f.write("-- TestEng Database Schema\n")
        f.write("-- Generated from EF Core DbContext\n\n")
        f.write("USE [TestEng];\nGO\n\n")
        
        all_foreign_keys = []
        
        for entity_name, config in entities:
            print(f"Processing {entity_name}...")
            sql, fks = generate_sql_from_entity(entity_name, config)
            f.write(f"-- Table: {entity_name}\n")
            f.write(sql)
            all_foreign_keys.extend(fks)
        
        # Add foreign keys at the end
        if all_foreign_keys:
            f.write("\n-- Foreign Keys\n")
            for fk_column, constraint_name in all_foreign_keys:
                # Would need more parsing to get reference table
                f.write(f"-- {constraint_name}: {fk_column}\n")
    
    print(f"\n✓ SQL schema generated: {output_file}")
    print("\nNote: This is a basic schema. You may need to:")
    print("1. Review and adjust data types")
    print("2. Add foreign key ALTER TABLE statements")
    print("3. Add indexes")
    print("\nConsider using 'dotnet ef' tools for complete schema generation.")
    
    return 0

if __name__ == "__main__":
    sys.exit(main())
